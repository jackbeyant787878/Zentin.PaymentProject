# Slice: RefundOrder 退款（S3）

绑定 skill：add-domain-slice（见 08-domain-module-plan.md）

- 波次：W1（P1W4）· 模块 M2 · 状态：**代码已落地**（2026-11-29 用户确认契约后实施；非 broker 测试 48/48 绿，broker 依赖集成用例待环境）
- 边界依据：ADR-0007（已采纳）；接口面对照：legacy-parity/0003
- 基线：e06d8ab，守卫+集成 50/50 绿（2026-11-29 实测）

## 1. 供体证据

| 行为 | 供体 文件:行号 |
| --- | --- |
| 入口路由/权限 | `Payment.Api/Controllers/Refund/RefundOrderController.cs:55-56` |
| mchOrderNo/payOrderId 二选一 | 同上 :66-69 |
| 订单存在 + 必须 SUCCESS | 同上 :71-80 |
| 全额退款拒绝 / 可退余额校验 | 同上 :82-90、:98-107 |
| 在途退款串行守卫 | 同上 :92-95（`IsExistRefundingOrderAsync`） |
| 商户退款单号重复拒绝 | 同上 :113-116 |
| NotifyUrl 协议校验 | 同上 :118-121 |
| 先落库（生成态，无渠道交互） | 同上 :142-143 |
| 同步调渠道（Zentin 拆异步） | 同上 :146-149 |
| 渠道结果→状态映射（成功/失败/等待/系统异常） | 同上 :249-275 |
| 成功：利润重算+账单+商户通知 | 同上 :252-253 |
| 失败：也发商户通知 | 同上 :259 |
| 退款手续费=渠道 SPI 计算 | 同上 :215 |
| 超时关闭默认 now+2h | 同上 :226 |
| 成功时先改退款单再改订单（同事务） | `Application/Services/RefundOrderService.cs:178-192`（ADR-0007 引） |
| 退款额/次数/手续费仅成功时更新 | 同上 :201-222 |
| 回调幂等：非 ING 返回 false | 同上 :173-176、:234-237 |
| 超时关闭 STATE_CLOSED | 同上 :277-287 |
| 退款查询二选一 | `QueryRefundOrderController.cs:41-46` |

已确认（2026-11-29 补读）：`RefundOrderService.QueryMchOrderAsync:58-65` = MchNo 强制隔离 + (refundOrderId OR mchRefundNo) 匹配，FirstOrDefault。Zentin 查询 Handler 同语义。

## 2. 命令/查询契约（Application.Contracts）

| 契约 | 字段 | 语义 |
| --- | --- | --- |
| `CreateRefundOrderCommand` | MchNo, AppId, PayOrderId?, MchOrderNo?, MchRefundNo, RefundAmount, Currency="CNY", RefundReason, NotifyUrl?, ChannelExtra?, ExtParam?, ClientIp? | 校验顺序照 §1；建单 Created；RefundFeeAmount=0（ADR-0007 决策 5）；ExpiredTime=now+2h；出站 created 事件 |
| `MarkRefundProcessingCommand` | RefundOrderId, ChannelOrderNo | Created→Processing（供体 WAITING/UNKNOWN→ING :262-267）；S3 暴露端点供链路测试，B1 改适配器驱动 |
| `ConfirmRefundSuccessCommand` | RefundOrderId, ChannelOrderNo? | MarkSuccess 幂等 + 同 UoW `PayOrder.RecordRefund(refundAmount, refundFeeAmount)`；出站 success 事件 |
| `ConfirmRefundFailCommand` | RefundOrderId, ErrCode, ErrMsg | MarkFailed 幂等；出站 failed 事件（供体失败也通知 :259） |
| `CloseRefundOrderCommand` | RefundOrderId | Close（Created/Processing→Closed）；定时触发后续接 SchedulerJob |
| `GetRefundOrderQuery` | RefundOrderId? 或 MchNo+MchRefundNo? | 二选一，对齐供体查询 :41-46 |

结果：`CreateRefundOrderResult(RefundOrderId, State)`；查询返回 `RefundOrderDto`。

## 3. 状态迁移与幂等

```
Created ──MarkProcessing──► Processing ──MarkSuccess──► Success
   │                           │──MarkFailed───► Failed
   └────────Close──────────────┴───────────────► Closed
```

- 终态重复回调：直接 return，不抛异常不重发事件（聚合已实现，RefundOrder.cs:126-153）。
- 非法迁移抛 `InvalidOperationException`（聚合已实现）。
- 创建幂等：`(MchNo, MchRefundNo)` 唯一索引（已配置）。
- 在途串行：应用层 `HasRefundingOrderAsync` + filtered unique index `[State] IN (0, 1)`（已在 InitialCreate :1516-1517）；唯一键冲突映射为"存在在途退款"业务错误。

## 4. 领域事件与出站

| 事件 | 触发 | topic（新增常量） | 消费端 |
| --- | --- | --- | --- |
| `RefundOrderCreatedDomainEvent`（新增，Create 内 AddDomainEvent） | 建单 | `zentin.refundorder.created` | S3 无消费端（S5 渠道消费） |
| `RefundSuccessDomainEvent`（已有，PascalCase） | MarkSuccess | `zentin.refundorder.success` | 新增 `RefundOrderNotifyConsumer` |
| `RefundFailedDomainEvent`（新增，MarkFailed 内） | MarkFailed | `zentin.refundorder.failed` | 同上 |

- `UnitOfWork.MapToIntegrationEvent` 加 3 行显式 switch（禁反射）。
- 通知消费端：`MchNotifyRecord.Create(orderType: NotifyOrderType.Refund=2, Enums.cs:26)` 复用 S2 派发链（`MchNotifyDispatch` topic + 延迟重试）；幂等靠唯一索引+状态守卫，不吞异常。
- 聚合改动点：`MarkSuccess(string? channelOrderNo = null)` 补渠道单号回写（供体 :288）；Create/MarkFailed 补事件。

## 5. 持久化与端口

- 表 `RefundOrder`：配置/DbSet/索引齐备，**预期无新迁移**；收尾 `has-pending-model-changes` 必须 No changes。
- `IRefundOrderRepository` 新增标量端口 `SumSuccessRefundAmountAsync(payOrderId)`（供体 :98）；其余端口已有（IRefundOrderRepository.cs:8-12）。
- `IPayOrderRepository.GetByMchOrderNoAsync` 已有（:12），create 二选一 lookup 复用。
- 跨聚合回写（RefundOrder + PayOrder）同一次 `SaveChangesAsync`（ADR-0007 决策 1）。

## 6. API 面（Payment.Api）

`RefundOrderController`：`POST /api/refundorders`、`GET /{id}`（含 mchRefundNo 查询参数）、`POST /{id}/processing`、`POST /{id}/confirm-success`、`POST /{id}/confirm-fail`、`POST /{id}/close`。
权限码：`pay:refund:create/query/processing/confirm/close`。`Program.cs` 显式 `AddScoped<RefundOrderNotifyConsumer>()`。

## 7. 测试清单（红-绿）

1. 聚合：Create 不变量（金额<=0、超支付额）、全部非法迁移、终态幂等（先红）。
2. Handler 集成（WebApplicationFactory + 独立 localdb）：校验顺序矩阵、重复 mchRefundNo、超退、在途并发（索引冲突→业务错误）、成功回写 PayOrder.RefundAmount/MchFeeAmount + raw SQL 断言 `Cap.Published` 行、重复回调单记录。
3. 消费端：success/failed 各建一条 Refund 类型 MchNotifyRecord 并进派发链；重复投递单记录。

## 8. 差异与延后

- 有意差异：创建与渠道调用拆分（ADR-0007 决策 4）；在途守卫覆盖 Created（供体仅 ING）；outbox 替代双写。
- 延后：手续费计算 S5；利润/账单 S6（订阅 success 事件）；渠道调用 B1/S5；商户验签 P5。
- 收尾：/legacy-parity 补 0004、docs/03 第 2 行更新、/code-review-gate、度量。