# 08 · 领域模块迁移计划（skill 驱动）

> 视图：按 M1–M6 领域模块组织"下一个落地谁"。排期与阶段 DoD 以 `05` 为准，可靠性缺口以 `07` 为准；本文件决定**模块顺序与每个切片绑定哪个 skill**。
> 铁律：一次一个切片；每个切片开工第一动作是调用绑定 skill（自动触发词见第 3 节）。

---

## 1. 模块 → 切片 → skill 矩阵

| 模块 | 切片（03 编号） | 现状 | 主 skill | 辅助 skill |
| --- | --- | --- | --- | --- |
| M1 Payment | 1 PayOrder、4 MchNotifyRecord | ✓ 已落地（参考实现） | add-domain-slice | — |
| M2 Refund | 2 RefundOrder | 实体/EF/仓储 ✓，Handler/API — | add-domain-slice | ef-migration、legacy-parity、code-review-gate |
| M3 Transfer | 3 TransferOrder | 同上 | add-domain-slice | 同上 |
| M4 Division | 17-20 接收方/接收组/分账记录/利润 | 实体 ✓，部分缺 DbSet | add-domain-slice | 同上 |
| M5 Access | 5-16 支付方式/通道/渠道定义参数/商户/应用/门店/ISV/代理/费率/码牌 | 实体 ✓，多数缺 DbSet/Handler | add-crud-slice | ef-migration、legacy-parity、code-review-gate |
| M6 Ledger | 21 AccountBill + 非供体（对账/会员/申请） | 部分实体 ✓ | add-domain-slice（流水）/ add-crud-slice（会员配置） | 同上 |
| 渠道轨道 | 15 渠道（03 §3） | 未开始 | port-channel（**B1 开工前必建**） | legacy-parity |

---

## 2. 落地波次（与 05 排期对齐）

| 波次 | 05 位置 | 模块/切片 | 绑定 skill | 验证目标 |
| --- | --- | --- | --- | --- |
| W1 | P1 W4（S3） | M2 退款：Create/Confirm 命令 + 退款通知复用 S2 + R4 退款版 | add-domain-slice | skill 首次实战；退款事件入契约快照 |
| W2 | P1 W5 | M3 转账 + M5 路由四件套（PayInterfaceDefine/Config、MchPayPassage、PayWay） | add-domain-slice + add-crud-slice | 两个 skill 各跑一遍 |
| W3 | P1 W6 收口 | R1 重发、R2 契约快照、R4 Fake 补单（07） | add-domain-slice / 测试自建 | 主链 E2E + 可靠性闭环 |
| W4 | P2 W7-W9 | M5 剩余：商户/应用/门店 → ISV/代理 → 费率/码牌（8 切片） | add-crud-slice | 模板复制吞吐；密钥加密与脱敏 DoD |
| W5 | P3 W10-W13 | M4 分账四切片 + M6 AccountBill；R5 广播语义 | add-domain-slice | 分账不变量；多消费组 |
| W6 | P6 | M6 对账/会员/申请 | add-crud-slice / add-domain-slice | 22 切片状态表填满 |
| 并行 | B1 前 | 建 port-channel skill；微信 wxpay 六动作 | port-channel | SPI 够用性 |

每波结束：更新 `03` 进度、`05` §7 度量、必要时 ADR；skill 本身踩坑当天改 SKILL.md（docs/06 §2.5 触发条件同样适用 skill）。

---

## 3. skill 触发保证

已落地 5 个 skill 于 `.qoder/skills/`（本会话已验证加载）：

| skill | 自动触发词示例 | 手动调用 |
| --- | --- | --- |
| add-domain-slice | 落地/实现/迁移 退款、转账、分账、账户流水、领域事件、消费端 | `/add-domain-slice` |
| add-crud-slice | 落地/实现 管理模块、CRUD、配置接口、分页、M5 接入配置 | `/add-crud-slice` |
| ef-migration | 新增表/字段/索引、修 EF 模型、生成迁移 | `/ef-migration` |
| legacy-parity | 对照供体、行为对齐、确认供体语义、切片收尾差异表 | `/legacy-parity` |
| code-review-gate | 提交前检查、review、验收、切片收尾 | `/code-review-gate` |

保证机制：
1. frontmatter `description` 含上述触发词，新会话自动加载 metadata，命中即加载正文。
2. 切片契约模板（05 §4.1）首行加 `绑定 skill：<name>`；开工会话第一句调用该 skill。
3. skill 内容变更后 `/skills reload` 或新会话生效。
4. `port-channel` 尚未建：B1 微信开工的前置任务，内容源 = 03 §3 移植规则 + 02 §4 SPI + 供体适配器语料。

---

## 4. 与 05 / 07 的关系

- `05` = 时间视图（周/阶段/DoD）；`08` = 模块视图（顺序/skill 绑定）；`07` = 可靠性视图（R1–R6）。
- 冲突时：排期听 05，切片内容与 skill 绑定听 08，可靠性条目听 07。
- 三个文件都不写业务规则细节——那在 `docs/slices/<slice>.md` 与供体源码里。