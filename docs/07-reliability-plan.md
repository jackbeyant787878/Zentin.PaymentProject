# 07 · 可靠性缺口落地计划

> 来源：一份 AWS 微服务技术架构师 JD 的技术点映射（2026-11-26）。
> 结论：约半数技术点已落地（见第 1 节证据），真缺口编为 R1–R6 六个切片，插入 `05-migration-plan.md` 现有阶段，**不新开平行路线**。
> AWS 专属项（ECS/EKS/Lambda/IaC/AWS 认证）不适用本仓库自托管栈，等价物见第 4 节。

---

## 1. 已落地基线（映射时核实，2026-11-26）

| JD 技术点 | 证据 |
| --- | --- |
| Outbox / 最终一致性 | CAP SqlServer outbox，UoW 业务写入+发消息同事务（ADR-0006） |
| 幂等 / 重复消息 | 下单与通知唯一索引；退款在途 filtered unique index `[State] IN (0, 1)`；`MarkSuccess` 幂等守卫 |
| 重试 / 超时 | CAP 重试；通知 count×30s 延迟重试×6；mch-notify 15s 超时 |
| 出站熔断/退避/限流/隔离 | `ResilienceServiceCollectionExtensions.cs:23` `AddStandardResilienceHandler` 挂 `ConfigureHttpClientDefaults`；EF `EnableRetryOnFailure`（`InfrastructureExtensions.cs:19`） |
| 健康检查 | `/health` 含 sqlserver/redis/rabbitmq（`InfrastructureExtensions.cs:34-37`） |
| ADR / 技术债路线 | adr/0006、0007；AGENTS.md TD-01~11 |
| Unit / Integration 测试 | 53 个测试，含真实 localdb 集成测试 + EF 模型守卫闸门 |
| 多租户模型 / SLI 雏形 | IsvNo/AgentNo/MchNo 三号落库；docs/02 §10 非功能目标表 |

**缺口**：入站限流、DLQ 运维闭环、结果不确定性收敛（查单补单）、事件契约测试、广播语义、分布式追踪。对应 R1–R6。

---

## 2. 切片计划

每个切片按 `05` 第 4 节 10 步模板执行；一次只做一个。估时按每周 15h 节奏。

### R1 · 通知重发与失败消息运维闭环（P1 收口，约 4h）

**JD 映射**：Retry/DLQ/消息重放/失败恢复（20、23）。

**现状缺口**：CAP 失败消息停留在 `Cap.Published`/`Cap.Received` 的 `StatusName='Failed'` 行，Dashboard 可手动重推，但商户通知失败后**无业务侧重发入口**；供体有。

**供体证据**：
- `AGooday.AgPay.Manager.Api/Controllers/Order/MchNotifyController.cs:76-97`：`POST resend/{notifyId}`，权限码 `ENT_MCH_NOTIFY_RESEND`；仅 `State == STATE_FAIL` 允许重发，否则 BizException。
- `AGooday.AgPay.Application/Services/MchNotifyRecordService.cs:117-124`：重发时 `NotifyCountLimit += 1`、`State = STATE_ING`，再发 MQ。

**交付物**：
1. Domain：`MchNotifyRecord.Resend()` —— 守卫 `State == Failed`（非法抛领域异常），`NotifyCountLimit += 1`、`State = Notifying`，抛 `MchNotifyResendRequestedDomainEvent(NotifyId)`。
2. Infrastructure：UoW 映射表加一行 → `MchNotifyDispatch` 立即消息（复用 S2 消费端，不写新消费者）。
3. Manager.Api：`POST /api/mch-notify/resend/{notifyId}` + 显式权限码；失败消息列表查询端点（只读 `Cap.Published/Received` 的 Failed 行，分页，仓储内完成）。
4. 测试：Resend 状态机单测（Failed→Notifying、非 Failed 抛异常、limit+1）；集成测试（重发后 outbox 出现 dispatch 行、消费端再投一次）。

**DoD**：守卫单测绿；集成测试证明"重发→outbox→消费"闭环；权限码生效；docs/03 与 legacy-parity/0002 补差异记录。
**差异预告**：供体重发直接发 MQ（与状态更新非原子）；Zentin 走 UoW outbox 同事务，消除双写窗口。

### R2 · 集成事件契约快照测试（P1 收口，约 3h）

**JD 映射**：Contract Testing、API/Event Contract 演进兼容（12、24）。

**现状缺口**：集成事件是裸 record，改字段/改 topic 无守卫，跨服务变更兼容性靠人眼。

**交付物**（无供体对照，属自建能力）：
1. `Zentin.Payment.Domain.Tests/IntegrationEventContractTests.cs`：对每个 IntegrationEvent（当前 `PayOrderPaidIntegrationEvent`、`MchNotifyDispatchIntegrationEvent`，S3 后含退款事件）反射取公共属性 `(Name, PropertyType.FullName)` 排序拼快照，与测试内基线常量断言相等；topic 常量一并快照。
2. 规则写进测试注释与 docs/06：**破坏性变更（删/改字段、改类型、改 topic）必须红**； additive 变更须在同一提交更新基线并在 legacy-parity 记录。
3. 每新增集成事件的切片，DoD 增加"契约快照已更新"一项。

**DoD**：快照测试绿；演示一次故意改字段名→红→还原（证据贴输出）。

### R3 · 入站按 AppId 限流（P5 W17，约 4h）

**JD 映射**：限流/隔离降低故障扩散（29、30）。

**现状缺口**：出站韧性已全量接线，入站零限流；docs/02 §7 与 docs/05 W17 已规划未落地。

**交付物**（无供体对照，自建）：
1. Api：`AddRateLimiter` 分区令牌桶，分区键 = 请求中的 `AppId`（签名参数/头），未识别 AppId 归全局分区；参数走配置 `RateLimit:PerAppId:{PermitLimit,WindowSeconds,QueueLimit}`。
2. 超限返回 429 + `Retry-After`；只挂 Payment.Api（机调入口），管理宿主不限。
3. 测试：集成测试突发请求断言 429 与放行配额；不同 AppId 互不影响。

**DoD**：docs/05 P5 DoD"超限返回 429"勾选；配置缺省时 no-op（本地开发不受影响）。

### R4 · 查单补单：结果不确定性收敛（P1 收口 Fake 版约 8h；真渠道版随 S5/B1）

**JD 映射**：外部 API 结果不确定/重复调用风险、补偿机制（21、22）。**支付可靠性核心缺口**。

**供体证据**：
- `AGooday.AgPay.Payment.Api/Jobs/PayOrderReissueJob.cs:16` 页大小 100；`:31-32` 锁 10min / 最大执行 15min；`:43-50` 查询条件 = 支付中 **且创建时间在最近 10 分钟内**；`:71-76` 异常即退出防死循环。
- `AGooday.AgPay.Components.Third/Services/ChannelOrderReissueService.cs:52-60` 查单 SPI 缺失仅记日志返回 null；`:76-89` CONFIRM_SUCCESS→改成功+后续业务、CONFIRM_FAIL→改失败，其余状态不动；`:93-98` 单笔异常吞掉记日志（不拖垮整批）。
- 同构任务：`Jobs/RefundOrderReissueJob.cs`、`Jobs/TransferOrderReissueJob.cs`（退款/转账版，S3/S6 时对照落地）。

**交付物**：
1. Application：`ReissuePayingOrdersHandler` —— 经仓储端口分页取 `Paying 且 CreatedAt >= now-10min`（端口返回 `IReadOnlyList`，分页在仓储内）；逐单调 `IPayOrderQueryService`（S5 前用 `FakePayOrderQueryService`），结果走 `MarkSuccess`/`MarkFail` 已有幂等守卫；单笔失败记日志继续（对齐供体），批次异常退出。
2. 调度：P5 前用本地 `BackgroundService` 定时触发（间隔可配）；P5 接 SchedulerJob 端点。分布式锁用 Redis（平台已有），锁 expiry 对齐供体 10min。
3. 退款版 `ReissueRefundingOrdersHandler` 随 S3 落地（查询条件 Processing，回写走 `RefundOrder.MarkSuccess/MarkFailed` + `PayOrder.RecordRefund` 同事务）。
4. 测试：Fake 查单返回成功/失败/未知三分支集成测试；重复补单不重复发事件（幂等守卫）；窗口外订单不被扫到。

**DoD**：三分支 + 幂等 + 窗口测试绿；与供体差异（锁实现、调度宿主）写 legacy-parity。
**边界**：UNKNOWN 不改状态、等下一轮——不猜语义（铁律 10）。

### R5 · 事件广播语义 ADR + 多消费组（P3 W12，约 3h）

**JD 映射**：竞争消费 vs 事件广播、队列与发布订阅选择（19）。

**现状**：CAP 同 consumer group 内竞争消费、跨 group 广播；当前 `PayOrderPaid` 只有通知一个消费方，语义未被真实使用。

**交付物**：
1. `docs/adr/0008-event-broadcast-vs-competing-consumers.md`：记录 group 命名规则（`zentin.<module>.<purpose>`）、哪些事件广播（PayOrderPaid/RefundSuccess）、哪些点对点（MchNotifyDispatch）、新增消费方的注册与契约快照义务。
2. P3 账务/分账消费 `PayOrderPaid` 时各用独立 group；集成测试断言两个 group 各收到一次、同 group 双实例竞争不重复。

**DoD**：ADR 落地；双 group 测试绿。此前不做空转抽象。

### R6 · 分布式追踪与 TraceId 穿透（P6，约 6h，可延后）

**JD 映射**：Log/Metrics/Distributed Tracing 全链路（27、51）。

**现状**：Serilog 工程已在（含 Seq sink）；缺 OpenTelemetry 与 TraceId 跨 CAP 传播。

**交付物**：Api 接 OpenTelemetry（ASP.NET Core + HttpClient + EF instrumentation）；UoW 发布时把当前 `Activity.TraceId` 写入 CAP headers，消费端日志 enrich 同 TraceId；集成测试断言发布行 headers 含 trace 键。
**DoD**：一次下单→outbox→消费日志可用同一 TraceId 串起（贴日志证据）。

### 附 · ADR-0007 补遗：为什么不需要完整 Saga

退款链"创建→渠道调用→确认/失败"的补偿 = 退款失败路径 + R4 查单收敛；单体内跨聚合回写走单 UoW 事务（ADR-0007 决策 2）。引入 Saga 框架会增加协调器与状态存储，收益为零。此节随 R4 开工时补写，作为 trade-off 记录。

---

## 3. 路线图插入点（已同步改 05）

| 切片 | 插入位置 | 前置 |
| --- | --- | --- |
| R1 | P1 W6 收口 | S3 完成（通知链复用） |
| R2 | P1 W6 收口 | 无（S3 事件一并快照） |
| R4 Fake 版 | P1 W6 收口 | 无；真渠道版随 S5/B1 |
| R3 | P5 W17 | 无 |
| R5 | P3 W12 | 账务消费方存在 |
| R6 | P6 | 无 |

弹性原则不变：落后时 R6 先砍，R4 不砍（资金链路）。

---

## 4. 不适用项与等价物

| JD 项 | 等价物（本仓库） |
| --- | --- |
| SQS 异步工作流 | RabbitMQ + CAP（outbox/延迟/重试/DLQ 语义齐全） |
| CloudWatch / 日志指标 | Serilog + Seq（已有工程）；R6 补 OTel |
| IAM / 密钥管理 | IdentityServiceCenter 签发 + 网关验签；渠道密钥 AES-GCM（P2） |
| ECS/EKS/Lambda / IaC / AWS 认证 | 自托管 Docker + 一键部署脚本；练手期不上 AWS |