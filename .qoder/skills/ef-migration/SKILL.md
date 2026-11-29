---
name: ef-migration
description: 为 Zentin.Payment 增改 EF Core 配置并生成/校验迁移。当需要新增表、字段、索引、修复 EF 模型错误、或任何切片涉及持久化变更（含 filtered unique index）时使用。
---

# EF 配置与迁移

## 前置检查
1. EF 模型守卫必须绿：`dotnet test Zentin.Payment.Domain.Tests/Zentin.Payment.Infrastructure.Tests.csproj --nologo -v q`。红了先修模型。
2. 该实体只有一份 `IEntityTypeConfiguration`；目标表名未被其他实体占用。

## 步骤
1. 写/改 `<X>EntityTypeConfiguration`。
2. 枚举默认值写 `HasDefaultValue(EnumMember)`，不能写 `0`；`bool` 写 `HasDefaultValue(false)`（`HasConversion<byte>()` 后默认值类型必须匹配转换后类型）。
3. 金额 `bigint`（long 分），费率 `decimal` + `HasPrecision(20, 6)`，时间 `datetime2`。
4. 在途幂等索引：`builder.HasIndex(...).IsUnique().HasFilter("[State] IN (0, 1)")`，filter 字面量与枚举存储值核对。
5. 生成迁移（Infrastructure 自带设计时工厂，project 与 startup 都用它）：
   `dotnet ef migrations add <Name> --project Zentin.Payment.Infrastructure --startup-project Zentin.Payment.Infrastructure --output-dir Migrations`
6. 逐行检查生成的 `Up()`：表、列、索引、FK、filter 与预期一致；`Down()` 对称。
7. 模型守卫：`dotnet ef migrations has-pending-model-changes --project Zentin.Payment.Infrastructure --startup-project Zentin.Payment.Infrastructure` 必须输出 No changes。
8. 本地库 `database update` 验证（测试用独立 localdb 自动 Migrate）。

## 验收
- 守卫测试全绿；`has-pending-model-changes` = No changes；无表名冲突；无非预期表/列。

## 常见失败模式
- `HasDefaultValue(0)` 用在枚举/bool → 模型构建抛异常，build 绿也跑不起来。
- 两份配置指向同一实体 → 静默覆盖，FK/索引不可复现。
- 两实体映射同一表名 → 模型验证失败。
- 用 Api 作 startup-project → 缺 EFCore.Design 报错；用 Infrastructure。