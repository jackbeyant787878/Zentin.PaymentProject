# Legacy Parity 0005 · TransferOrder

## 1. Behavior comparison

| Behavior | Donor | Zentin | Status |
|---|---|---|---|
| MchOrderNo dedup before create | `TransferOrderController.cs:67-71` | `CreateTransferOrderCommandHandler.cs:20-21` | Aligned |
| NotifyUrl protocol check (http/https only when non-empty) | `TransferOrderController.cs:73-76` | `CreateTransferOrderCommandValidator.cs:26-29` | Aligned |
| ClientIp fallback to request IP | `TransferOrderController.cs:181` | `TransferOrderController.cs:25` (controller) + handler receives pre-filled | Aligned |
| TransferId = "T" + snowflake | `SeqUtil.cs:67-70` (donor), `TransferOrderController.cs:164` | `CreateTransferOrderCommandHandler.cs:17` | Aligned |
| Currency default CNY | `TransferOrderRQ` (no [Required] on Currency) | `CreateTransferOrderCommandHandler.cs:33` | Aligned |
| Either-or query: transferId OR mchOrderNo, mchNo isolation | `TransferOrderService.cs:33-38` | `GetTransferOrderQueryHandler.cs:15-30` | Aligned |
| Create does NOT call channel; separate Process endpoint | `TransferOrderController.cs:52-150` (single endpoint does all) | Split: Create + Process (deferred B1) | Intentional difference |
| Two-step state update (INIT→ING→FINAL) | `TransferOrderService.cs:148-227` | Aggregate methods: MarkProcessing (Created→Processing, deferred), MarkSuccess (→Success, idempotent), MarkFailed (→Failed, idempotent), Close (→Closed, idempotent) | Intentional difference |
| State idempotency via DB state guard | `TransferOrderService.cs:150-153,168-171,189-192` | Aggregate-level: return early on terminal states | Intentional difference |
| MchNotifyRecord creation on success/fail | `TransferOrderController.cs:214,220` | Deferred (B1) | Deferred |
| Channel interface config check (app has ifCode) | `TransferOrderController.cs:88-92` | Deferred (Slice 7 PayInterfaceConfig not built) | Deferred |
| EntryType support validation | `TransferOrderController.cs:100-103` | Deferred (channel adapter B1) | Deferred |
| AgentInfo/IsvInfo context loading | `TransferOrderController.cs:156-157` | Deferred (P2 slices 12-13) | Deferred |
| Channel call (TransferAsync) | `TransferOrderController.cs:117-118` | Deferred (B1 channel adapter) | Deferred |
| MarkSuccess idempotency (duplicate callback) | N/A (donor guards at DB service layer) | Aggregate returns early; no duplicate event | Intentional improvement |
| MarkFailed idempotency | N/A (donor guards at DB service layer) | Aggregate returns early; preserves first errCode | Intentional improvement |
| Close idempotency | N/A (donor has no close) | Aggregate returns early | New feature |

## 2. Still deferred

| Item | Dependency | Stage |
|---|---|---|
| ProcessTransferOrder (MarkProcessing + channel call) | B1 channel adapter | W3/B1 |
| Transfer notify consumer (MchNotifyRecord) | B1 channel adapter | B1 |
| Channel notice/callback endpoint | B1 channel adapter | B1 |
| AgentInfo/IsvInfo/MchInfo context | P2 slices 9-13 | W7-W8 |

## 3. Verification

```bash
dotnet build Zentin.Payment.slnx --nologo           # 0 errors
dotnet test Zentin.Payment.Domain.Tests/Zentin.Payment.Infrastructure.Tests.csproj --nologo -v q --filter "FullyQualifiedName~TransferOrderTests"  # 6/6
dotnet test Zentin.Payment.Domain.Tests/Zentin.Payment.Infrastructure.Tests.csproj --nologo -v q --filter "FullyQualifiedName~TransferOrderApiIntegrationTests"  # 9/9
dotnet test Zentin.Payment.Domain.Tests --nologo -v q  # full suite pass
```

## 4. AI metrics

| Metric | Value |
|---|---|
| First-pass rate | Domain 4/6 (MarkFailed/Close idempotency bugs); fixed in 1 round |
| Rework rounds | 1 |
| Human intervention | 0 |