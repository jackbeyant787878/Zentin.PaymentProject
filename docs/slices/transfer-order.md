# Slice: TransferOrder

Binding skill: add-domain-slice

## Donor evidence

| Behavior | Source |
|---|---|
| Single endpoint creates transfer order, calls channel, processes result | `TransferOrderController.cs:52-150` |
| MchOrderNo duplicate check | `TransferOrderController.cs:67-71` |
| NotifyUrl protocol validation (http/https) | `TransferOrderController.cs:73-76` |
| Merchant/app context loading | `TransferOrderController.cs:78-83` |
| App has channel interface configured check | `TransferOrderController.cs:88-92` |
| ITransferService factory lookup by IfCode | `TransferOrderController.cs:94-98` |
| EntryType support validation | `TransferOrderController.cs:100-103` |
| Generate TransferId = "T" + snowflake, fill from context | `TransferOrderController.cs:161-190` |
| ClientIp fallback to request IP | `TransferOrderController.cs:181` |
| Currency default CNY | `TransferOrderRQ` has no [Required] on Currency |
| Either-or query: transferId OR mchOrderNo, with mchNo isolation | `TransferOrderService.cs:33-38` |
| State transitions: INIT(0) → ING(1) → SUCCESS(2)/FAIL(3) | `TransferOrderService.cs:148-227` |
| State guard: UpdateInit2Ing requires INIT | `TransferOrderService.cs:150-153` |
| State guard: UpdateIng2Success requires ING | `TransferOrderService.cs:168-171` |
| State guard: UpdateIng2Fail requires ING | `TransferOrderService.cs:189-192` |

## Commands / Queries

| Name | Input | Output | Permission |
|---|---|---|---|
| CreateTransferOrder | MchNo, MchName, AppId, MchOrderNo, IfCode, EntryType, Amount, AccountNo, NotifyUrl, TransferDesc?, Currency?, MchType?, AccountName?, BankName?, ClientIp?, ChannelExtra?, ExtParam? | TransferOrderDto | `pay:transfer:create` |
| GetTransferOrder | MchNo, TransferId? / MchOrderNo? (either-or) | TransferOrderDto | `pay:transfer:query` |
| CloseTransferOrder | MchNo, TransferId? / MchOrderNo? (either-or) | void | `pay:transfer:close` |
| ConfirmTransferOrderSuccess | TransferId, ChannelOrderNo | void | `pay:transfer:confirm` |
| ConfirmTransferOrderFail | TransferId, ErrCode, ErrMsg | void | `pay:transfer:confirm` |

## Validation rules

1. MchNo, MchOrderNo, IfCode, EntryType, AccountNo: not empty
2. Amount > 0
3. NotifyUrl: if non-empty, protocol must be http/https
4. Currency: default "CNY"
5. Query/Close: transferId and mchOrderNo cannot both be empty

## State transitions

| From | To | Trigger | Method |
|---|---|---|---|
| Created(0) | Processing(1) | Channel accepts | MarkProcessing (deferred B1) |
| Processing(1) | Success(2) | Channel callback success | MarkSuccess |
| Processing(1) | Failed(3) | Channel callback failure | MarkFailed |
| Created(0)/Processing(1)/Failed(3) | Closed(4) | Manual close | Close |

## Idempotency

- `(MchNo, MchOrderNo)` unique index prevents duplicate creation
- MarkSuccess idempotent on already-successful transfer (returns early)
- MarkFailed idempotent on already-failed transfer
- Close idempotent on already-closed transfer

## Domain events

- `TransferSuccessDomainEvent` → outbox: `zentin.transferorder.success` (UoW mapping)

## Table mapping

Existing; no schema changes needed.

## Differences from donor

| Difference | Reason |
|---|---|
| Create does NOT call channel; separate Process endpoint (deferred B1) | DDD: one aggregate operation per command |
| No AgentInfo/IsvInfo context loading on create | Slices 12-13 not built (P2); AgentNo/IsvNo fields left null |
| No MchInfo/MchApp context validation on create | Slices 9-10 not built (P2); MchName passed by caller |
| No PayInterfaceConfig app-config check | Slice 7 not built (P1 W5) |
| No EntryType support validation | Needs channel adapter (B1) |
| No MchNotifyRecord created on success/fail | Notify consumer deferred to B1 |
| TransferId uses SnowflakeIdGenerator (numeric) instead of "T" prefix | Zentin snowflake has no type prefix; SeqUtil.GenTransferId() preserved for future use |
| Closed state (4) added; donor has no explicit close | Zentin DDD adds Close as a first-class action |

## Deferred

| Item | Blocks |
|---|---|
| ProcessTransferOrder (MarkProcessing + channel call) | B1 (channel adapter) |
| Transfer notify consumer (MchNotifyRecord creation) | B1 |
| Channel notice callback endpoint | B1 |
| AgentInfo/IsvInfo/MchInfo context loading | P2 (slices 9-13) |

## Test checklist

- [ ] Create with valid params → success
- [ ] Create duplicate MchOrderNo → rejected
- [ ] Create with invalid NotifyUrl protocol → rejected
- [ ] Create with zero/negative amount → rejected
- [ ] Query by transferId → returns DTO
- [ ] Query by mchOrderNo → returns DTO
- [ ] Query with wrong mchNo → not found
- [ ] Query with both empty → rejected
- [ ] Close created transfer → state=Closed
- [ ] Close already-closed → idempotent
- [ ] ConfirmSuccess → state=Success, event raised
- [ ] ConfirmSuccess idempotent → no duplicate event
- [ ] ConfirmFail → state=Failed
- [ ] State machine unit tests (domain) → all invalid transitions rejected

## Verification

```bash
dotnet build Zentin.Payment.slnx --nologo
dotnet test Zentin.Payment.Domain.Tests/Zentin.Payment.Infrastructure.Tests.csproj --nologo -v q
dotnet test Zentin.Payment.Domain.Tests --nologo -v q
```