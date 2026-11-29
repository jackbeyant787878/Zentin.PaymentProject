---
name: add-crud-slice
description: 在 Zentin.Payment 落地配置/CRUD 型切片（商户、应用、门店、ISV、代理商、支付方式、商户通道、渠道定义/参数、费率、二维码/码牌等管理接口）。当用户要求实现、落地某管理模块、CRUD 五件套、配置接口、分页查询或 M5 接入配置时使用。
---

# 配置 CRUD 垂直切片

## 前置检查
1. 读 `AGENTS.md` 铁律与 DoD；查 `docs/03` 该切片现状（实体/EF/DbSet/仓储哪列缺）。缺 DbSet 的先补，配置隐式进模型不等于可查。
2. 读供体对应服务拿校验与查询语义：`D:\Projects\agpayplus\aspnet-core\src\AGooday.AgPay.Application\Services\`（只读），结论带 `文件:行号`；不猜。
3. 契约 `docs/slices/<slice>.md`：命令/查询表 + 权限码 + 校验规则 + 分页排序字段白名单。

## 步骤（五件套 + 持久化）
1. Domain：实体/聚合 + `Create` 守卫；纯配置实体无状态机就不造领域事件。
2. Infrastructure：一份 EF 配置 + DbSet；迁移调用 `/ef-migration`。
3. Contracts：Create/Update/Delete Command + Get/Paged Query + DTO。
4. Application：Handler + FluentValidation Validator；分页/排序/过滤在仓储内部完成；排序字段走白名单映射，禁止动态拼接（注入面）。
5. 仓储：`GetPagedAsync` 返回 `PagedResult<T>`；禁 `IQueryable` 出 Application。
6. Api：CRUD 端点 + 显式权限码；宿主归属按 `docs/03` §5（Manager/Merchant/Agent）；统一响应。
7. 测试：Validator 边界 + 分页集成测试 + 租户隔离（A 商户查不到 B 商户数据）。
8. 写回：`docs/03` 该行、`/legacy-parity` 差异表、度量；收尾 `/code-review-gate`。

## 验收
- build 0 errors；EF 守卫绿；全量测试绿；新代码零 CS8618。
- 每个写端点有权限码；分页不加载全表；排序无注入面。

## 常见失败模式
- 漏 DbSet：实体在模型里但仓储查不到，迁移还会意外带表。
- 排序字段直接拼进查询 → 注入面；必须白名单。
- 漏权限码 → DoD 不合格。
- 把校验/业务规则写进 Handler 而不是聚合或 Validator。
- 一次做整个模块所有表 → 一次一个切片，批量靠模板复制不靠并行。