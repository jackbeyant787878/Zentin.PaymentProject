# 0004 — RefundOrder 退款切片（S3）供体对照

对照基线：供体锁定 `ba61fea9`；Zentin 工作树（S3 落地后，未提交）。
绑定契约：`docs/slices/refund-order.md`；边界决策：ADR-0007。

## 1. 对齐

| 行为 | 供体证据 | Zentin 对应 |
| --- | --- | --- |
| mchOrderNo/payOrderId 二选一 | `Payment.Api/Controllers/Refund/RefundOrderController.cs:66-69` | `CreateRefundOrderCommandValidator`（跨属性 Must） |
| 订单存在 + mchNo 隔离 | 同上 :71-75；`Application/Services/RefundOrderService.cs:58-65` | `CreateRefundOrderCommandHandler.FindPayOrderAsync`。供体怪癖：查**支付单**为空却抛"退款订单不存在"（:74），按原文直译为 "Refund order does not exist"，未擅自修正语义 |
| 支付单必须 SUCCESS | 同上 :77-80 | Handler 状态守卫 |
| 全额退款拒绝（RefundState/RefundAmount 双条件） | 同上 :82-85 | Handler 同双条件 |
| 可退余额校验（订单累计 + 退款单累计两处） | 同上 :87-90、:104-107 | Handler + `SumSuccessRefundAmountAsync` |
| 在途退款串行守卫 | 同上 :92-95 | `HasRefundingOrderAsync`（口径差异见 §2） |
| 退款单累计成功额 >= 支付额拒绝 | 同上 :98-102 | Handler |
| 商户退款单号防重 | 同上 :113-116 | `IsExistByMchRefundNoAsync` + 唯一索引 UniMchNoMchRefundNo |
| NotifyUrl 仅 http/https | 同上 :118-121 | Validator（空值放行，同供体 IsNullOrWhiteSpace 前置） |
| 先落库、无渠道交互 | 同上 :142-143 | Create Handler 仅 AddAsync + SaveChanges |
| 退款单号 "R" + 雪花 | `Common/Utils/SeqUtil.cs:9,39-43` | `"R" + SnowflakeIdGenerator.GetSnowflakeId()` |
| 字段 copying（渠道支付单号/门店/代理/ISV/ExtParam） | 同上 :194-228 | `RefundOrder.Create` 可选参数 |
| 超时默认 now+2h | 同上 :226 | `DateTime.UtcNow.AddHours(2)` |
| 成功先改退款单再改订单、同事务 | `Application/Services/RefundOrderService.cs:178-192` | `ConfirmRefundSuccessCommandHandler` 单次 UoW SaveChanges |
| 退款额/次数/手续费仅成功时更新 | 同上 :201-222 | `PayOrder.RecordRefund`（wasProcessing 守卫） |
| 回调幂等：非 ING 不处理 | 同上 :173-176、:234-237 | 聚合终态直接 return + Handler wasProcessing |
| 失败也发商户通知 | `RefundOrderController.cs:259` | `RefundFailedDomainEvent` → `RefundOrderNotifyConsumer.HandleFailedAsync` |
| 成功回写渠道退款单号 | 同上 :288 | `MarkSuccess(string? channelOrderNo = null)` |
| 退款查询二选一 + mchNo 隔离 | `QueryRefundOrderController.cs:41-46`；`RefundOrderService.cs:58-65` | `GetRefundOrderQueryHandler` |
| 通知报文字段集 | `Components.Third/RQRS/Refund/QueryRefundOrderRS.cs:9-85` | `MchNotifyPayloadBuilder.BuildSignedJsonBody(RefundOrder,…)` |
| 签名怪癖保留（默认比较器排序、无尾 &、null 不进签名、MD5 大写） | `Common/Utils/AgPayUtil.cs` GetStrSort/GetSign（S2 已原样移植） | 复用 `GetSign`，未改 |
| 通知去重（单订单单记录） | `Components.Third/Services/PayMchNotifyService.cs:127-133` | `GetByOrderAsync` 去重 + Uni_OrderId_OrderType 兜底 |
| 超时关闭 CLOSED | `RefundOrderController.cs:277-287` | `RefundOrder.Close()`（触发方式差异见 §3） |

## 2. 有意差异

| 差异 | 原因 |
| --- | --- |
| 创建与渠道调用拆分：S3 只落库 + created 事件，`processing/confirm-*` 端点供链路测试 | ADR-0007 决策 4；B1 后由渠道适配器驱动 |
| 在途守卫覆盖 Created+Processing（供体仅 ING） | 与 filtered unique index `UQ_RefundOrder_InFlight [State] IN (0,1)` 同口径，强于查询守卫（ADR-0007 决策 3） |
| outbox 同事务替代"先改库再发通知"双写 | ADR-0006；CAP 至少一次 + 消费端去重 |
| 唯一索引冲突映射为业务错误，经 `System.Data.DataException` 基类捕获 | Application 保持零 EF 依赖；并发窗口兜底 |
| RefundFeeAmount 建单即 0 | ADR-0007 决策 5；渠道 SPI 计算随 S5 |
| REST 端点 + 权限码替代商户验签入口 | 接口面重构（legacy-parity/0003）；验签 P5 |
| 查询 mchNo 为显式参数 | 供体从验签上下文取 MchNo；Zentin 认证在网关/P5，先显式传参保持隔离语义 |
| 异常/校验/日志消息全部英文化（2026-11-29 i18n 批次） | 项目面向国际化；语义逐条对照供体原文直译，供体怪癖消息保留原语义（见 §1 订单存在行） |

## 3. 延后

| 项 | 供体证据 | 归属 |
| --- | --- | --- |
| 退款手续费 = 渠道 SPI 计算 | `RefundOrderController.cs:215` | S5 |
| 成功后利润重算 + 账单 | 同上 :252-253 | S6（订阅 success 事件） |
| 同步调渠道 / 渠道退款回调 | 同上 :146-149；`ChannelRefundNoticeController`（未读，B1 前置） | B1/S5 |
| 商户验签 | 同上 :62 | P5 |
| 超时关闭定时触发 | 同上 :226、:277-287 | SchedulerJob 接入（默认值已对齐） |
| Agent/Isv 名称 copying | 同上 :199-203（名称来自 config context 查询） | M5 配置切片（S3 仅 copy 编号） |

## 4. 待确认

无遗留。`RefundOrderService.QueryMchOrderAsync` 已于开工第一步补读（:58-65）。

## 5. AI 协作度量

- 首次通过率：Domain 红→绿 1 轮；build 编译修复 2 轮（枚举 using、DataException 替代 EF 引用），无业务返工。
- 人工介入：1 次（RabbitMQ 环境决策：用户确认连接均在云上，以代码准确性为准）。
- 测试证据：非 broker 用例 48/48 绿（`--filter FullyQualifiedName!~IntegrationTests`）；broker 依赖 16 用例（含本切片 10 个）本机无 RabbitMQ 暂不可跑，已编写待环境。