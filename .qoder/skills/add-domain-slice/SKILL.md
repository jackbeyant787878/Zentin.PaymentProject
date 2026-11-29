---
name: add-domain-slice
description: 在 Zentin.Payment 落地"状态机+领域事件"型业务切片（退款/转账/分账/账务/通知等聚合），Domain→Infrastructure→Application→Api 全链路含 outbox 与 CAP 消费端。当用户要求实现、落地、迁移某个支付业务切片、退款、转账、分账、账户流水、领域事件或消息消费端时使用。
---

# 状态机+事件型垂直切片

## 前置检查
1. 读 `AGENTS.md` §2 铁律、§5 DoD；读 `docs/02` §5 状态机与幂等表。
2. 契约先行：`docs/slices/<slice>.md` 必须存在（供体证据 `文件:行号`、命令/查询、状态迁移、幂等键、领域事件、表映射、差异）。不存在先写契约，不写代码。
3. 基线绿：`dotnet build` + EF 模型守卫。不绿先修基线，不开切片。
4. 参考实现照结构抄、不照业务抄：`Domain/Entities/Order/PayOrder.cs`、`Domain/Entities/Notify/MchNotifyRecord.cs`、`Application/Consumers/` 两个 CAP 消费者。

## 步骤
1. Domain 聚合：继承 `Abstractions/AggregateRoot`；`sealed`、私有 setter、私有构造 + 静态工厂 `Create`；不变量在工厂与方法内守卫（`ArgumentException` / `InvalidOperationException`）。金额 `long` 分、费率 `decimal`；禁止 `double`/`float`。
2. 枚举放 `Domain/Enums` 的嵌套静态类 `Enums`；引用写 `using static Zentin.Payment.Domain.Enums.Enums;`。
3. 状态只经聚合方法迁移；回调幂等：已是终态直接 `return`，不重复抛事件。领域事件命名 `<聚合><过去时>DomainEvent : IDomainEvent`（接口在 `Abstractions/AggregateRoot.cs`）。
4. 先写红测试：不变量 + 全部非法迁移 + 幂等（`Zentin.Payment.Domain.Tests`）。贴失败输出证明测试有效。
5. 仓储端口 `I<X>Repository`：只返回实体 / `IReadOnlyList<T>` / 分页结果 / 标量，禁 `IQueryable`。
6. Infrastructure：一个实体一份 `<X>EntityTypeConfiguration` + DbSet；在途幂等用 filtered unique index（`.HasFilter("[State] IN (0, 1)")`）；迁移调用 `/ef-migration`。
7. Contracts：Command/Query + DTO；集成事件 record 与 topic 常量加进 `IntegrationEventTopics`（`Application.Contracts/IntegrationEvents/`）。
8. Application：Handler + FluentValidation Validator；跨聚合回写放在同一次 UoW `SaveChanges` 事务内；不 `new DbContext`、不拼 SQL。
9. 事件出站：在 `Infrastructure/UnitOfWork/UnitOfWork.cs` 的 `MapToIntegrationEvent` switch 加显式一行（禁反射扫描）。延迟消息用 `PublishDelayAsync` 且 `headers` 必须传 `new Dictionary<string, string>()`（传 null 会 NRE）。消费端 `[CapSubscribe]`；幂等 = 唯一索引 + 状态守卫 + 去重查询；不 try/catch 吞异常，靠唯一索引 + CAP 重试自愈。
10. Api：端点 + 显式权限码 + 统一响应；消费者在宿主 `Program.cs` 显式 `AddScoped` 注册。
11. 测试：仓储 / Handler / 消费端集成测试（`WebApplicationFactory` + 独立 localdb；消费者直接调用；outbox 用 raw SQL 断言 `Cap.Published`）。
12. 写回：调用 `/legacy-parity` 出差异表、更新 `docs/03` 该行、争议写 ADR、记度量；收尾调用 `/code-review-gate`。

## 验收
- `dotnet build Zentin.Payment.slnx --nologo` 0 errors；EF 守卫绿；全量测试绿；新代码零 CS8618。
- 无 `IQueryable` 出 Application；无第二份实体配置；outbox 与业务写入同事务。

## 常见失败模式
- Handler 写成事务脚本 → 业务规则必须下沉聚合。
- 忘加 UoW 映射行 → 领域事件静默丢失，测试必须断言 outbox 行。
- `PublishDelayAsync` headers=null → NRE（仅延迟路径）。
- 枚举 `HasDefaultValue(0)` → 模型建不起来，走 `/ef-migration` 检查。
- 顺手改无关文件 → 回退，记入 `docs/03` 待办。