# Legacy Parity 0006 · PayWay CRUD

## 1. Behavior comparison

| Behavior | Donor | Zentin | Status |
|---|---|---|---|
| WayCode to upper on create | `PayWayService.cs:35` | `CreatePayWayCommandHandler.cs:18` | Aligned |
| Duplicate WayCode check | `PayWayController.cs:62-65` | `CreatePayWayCommandHandler.cs:15-16` | Aligned |
| Paged list with filtering (WayCode exact, WayName contains, WayType exact) | `PayWayService.cs:48-56` | `PayWayRepository.GetPagedAsync` | Aligned |
| Sort whitelist (WayCode, WayName, WayType) | Donor: default order by WayCode desc | Zentin: whitelist switch, default WayCode desc | Intentional improvement (injection-safe) |
| Delete referential integrity check (MchPayPassage/PayOrder) | `PayWayController.cs:83-88` | Deferred (MchPayPassage/PayOrder not yet available) | Deferred to slice 6/1 |
| Update arbitrary fields | `PayWayController.cs:103-113` | `UpdatePayWayCommandHandler` updates WayName/WayType/State | Aligned |
| State toggle (Enable/Disable) | Donor: implicit via mapper | Zentin: explicit `entity.Enable()/Disable()` | Intentional improvement |

## 2. Still deferred

| Item | Dependency |
|---|---|
| Delete referential integrity check | Slice 6 (MchPayPassage) + Slice 1 (PayOrder) |
| GetWayTypeByWayCodeAsync (lookup) | Available when needed by routing |

## 3. Verification

```bash
dotnet build Zentin.Payment.slnx --nologo           # 0 errors
dotnet test --filter "FullyQualifiedName~PayWayTests"  # 4/4
dotnet test --filter "FullyQualifiedName~PayWayApiIntegrationTests"  # 5/5
dotnet test --filter "FullyQualifiedName!~IntegrationTests"  # 61/61 (was 57, +4 PayWayTests)
```

## 4. AI metrics

| Metric | Value |
|---|---|
| First-pass rate | 0/5 (missing IUnitOfWork → no DB persistence) |
| Rework rounds | 2 (UoW fix + paged test isolation) |
| Human intervention | 0 |
| Arch decision | Moved PagedResult<T> from Application.Contracts to Domain.Abstractions to avoid Domain→Application dependency |