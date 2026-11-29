---
name: code-review-gate
description: Zentin.Payment 提交前/声称完成前的铁律与 DoD 逐条检查闸门。当用户说提交前检查、review、验收、code review、切片收尾、或准备 git commit 时使用。
---

# 提交前闸门

## 检查清单（逐条给结论，不许"差不多"）
铁律（AGENTS.md §2）：
1. 依赖向内：Domain 无 `Microsoft.*`/EF/MediatR/AutoMapper/Newtonsoft 引用，无 Application 引用。
2. `IQueryable` 未出 Application（grep 仓储端口与 Handler 返回类型）。
3. 金额 `long` 分、费率 `decimal(20,6)`；无 `double`/`float` 参与金额。
4. 渠道适配器只反转依赖，签名/报文未"DDD 化"。
5. 无反射扫描注册、无 `BuildServiceProvider()`、无静态 ServiceResolver。
6. 跨模块只走端口/领域事件。
7. 本次只做一个切片：`git diff --stat` 文件数与范围核对，无关文件回退。
8. 完成证据：贴真实命令输出（build + EF 守卫 + 全量测试）。
9. 业务规则有供体 `文件:行号` 或"待确认"标记。

DoD（AGENTS.md §5）逐项：聚合单测 / 端口无 IQueryable / EF+DbSet+迁移+守卫绿 / Command+Handler+Validator / 权限码 / ≥1 真实库集成测试 / docs/03 更新 / legacy-parity / 争议 ADR / 度量。

## 执行命令
```bash
dotnet build Zentin.Payment.slnx --nologo -v q
dotnet test Zentin.Payment.Domain.Tests/Zentin.Payment.Infrastructure.Tests.csproj --nologo -v q
dotnet test Zentin.Payment.slnx --nologo -v q
git diff --stat
```

## 输出格式
表格：检查项 | 结论(过/不过/不适用+理由) | 证据。任一"不过"即阻止提交； destructive git 操作只给命令清单交用户执行。