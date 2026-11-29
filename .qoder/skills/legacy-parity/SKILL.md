---
name: legacy-parity
description: 将 Zentin.Payment 切片行为与供体 agpayplus 逐条对照并产出差异记录 docs/legacy-parity/。当完成切片、声称行为对齐、移植业务规则、或需要确认供体语义（查单/补单/通知/退款/费率）时使用；每条结论必须带供体 文件:行号。
---

# 供体行为对照

## 前置
- 供体只读：`D:\Projects\agpayplus\aspnet-core\src`，锁定 commit `ba61fea9cbbcd1c6940e5b3ef8b55284e2ab3eac`；不构建、不修改、不 pull。
- 对照面：`AGooday.AgPay.Application/Services`、各 `*.Api/Controllers`、`Components.Third/Services`、`*.Api/Jobs`。

## 步骤
1. 定位供体服务/控制器/Job，逐条摘行为（校验顺序、状态守卫、金额运算、重试参数、签名算法、默认值），每条带 `文件:行号`。
2. 与 Zentin 实现逐条比对，分三类：
   - **对齐**：语义一致（注明 Zentin 对应文件）。
   - **有意差异**：写明原因（如 outbox 同事务消除双写窗口、HttpClient 超时修正、filtered index 强于查询守卫）。
   - **延后**：写明归属阶段/切片（如渠道手续费随 S5、利润账务随 S6）。
3. 写 `docs/legacy-parity/NNNN-<slice>.md`：三类表 + 供体证据 + AI 度量（返工轮数/人工介入）。
4. 供体语义不明确处标"待确认"并提问；**禁止编造业务规则**。
5. 注意供体怪癖要保留或显式记录：签名排序用 culture-sensitive 默认比较器、签名字符串无尾 `&`、null 字段进报文不进签名等。

## 验收
- 每条行为有 `文件:行号`；差异三类齐全；无"待确认"遗留未提问项。

## 常见失败模式
- 用记忆或推测代替读源码 → 违反铁律 10。
- 把供体 bug 当语义移植（如 20000 秒超时）→ 记为有意差异并修正。
- 在第二份克隆 `C:\Users\jackb\source\repos\agpayplus` 上写文件 → 禁止，只读 D 盘供体。