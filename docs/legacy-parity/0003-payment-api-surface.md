# 0003 · Payment.Api 接口面对照（下单/查单/关单/回调/退款）

- 供体：`D:\Projects\agpayplus` @ `ba61fea9`（只读）
- 日期：2026-11-29
- 触发：用户质疑"Zentin 创建订单只落本地库、供体没有同名控制器"是否正常
- 范围：Payment.Api 控制器面；渠道适配器内部报文不在本记录（B1 另记）

## 1. 接口面映射

| 供体入口（文件:行号） | Zentin 现状 | 分类 |
| --- | --- | --- |
| `UnifiedOrderController.cs:46-48` `api/pay/unifiedOrder` | `PayOrderController.cs:18-24` `POST /api/payorders` | 有意差异：REST 命名；wayCode 收进命令参数 |
| `PayWay/AliBarOrderController.cs` 等 4 个按方式控制器（继承 `AbstractPayOrderController`，仅固定 wayCode） | 同一 create 端点 + WayCode 参数 | 有意差异：供体子类无独立业务逻辑，合并无语义损失 |
| `QueryOrderController.cs:32-34` `api/pay/query`（mchOrderNo/payOrderId 二选一 :39-44） | `GET /{id}?mchNo=` + `GET /by-mchorderno`（2026-11-30 补全，含 mchNo 隔离） | 有意差异（REST GET 拆两端点）；二选一与隔离已对齐 |
| `CloseOrderController.cs:46-48` `api/pay/close` | `POST /{id}/close?mchNo=` + `POST /close-by-mchorderno`（2026-11-30 补全隔离与二选一） | 对齐：状态守卫 INIT/ING（供体 :64-67）；渠道关单调用（供体 :84-115）→ 延后 B1 |
| `ChannelNoticeController.cs:47-49` `api/pay/return/{ifCode}`（及 doNotify 分支） | 无端点 | 延后 B1：验签/解析属渠道 ACL |
| `RefundOrderController.cs:55-56` `api/refund/refundOrder` | 无（S3 契约 `POST /api/refundorders`） | 延后 S3（本波次） |
| `QueryRefundOrderController.cs:34-35` `api/refund/query`（二选一 :41-44） | 无（S3 契约含查询） | 延后 S3 |
| `Refund/ChannelRefundNoticeController.cs`（未读） | 无 | 延后 B1/S5，开工前补读 |

## 2. 下单行为逐条

### 对齐
- **先落库、后渠道**：供体 `AbstractPayOrderController.cs:221-224` 新单入库，:223 注释"此时没有和任何上游渠道产生交互"；收银台分支 :158-164 同样只落库。Zentin create 只落本地库 + outbox 与此顺序一致。
- 商户单号重复拒绝：供体 :133-136 ↔ Zentin 唯一索引 + Handler 守卫（见 0001）。
- 状态机与回调幂等：见 0001。

### 有意差异
- 渠道调用位置：供体在下单请求内同步 `paymentService.PayAsync`（:231）；Zentin 拆为状态迁移端点（paying/confirm-*），渠道驱动留 B1 适配器（ADR-0003/0006）。
- MQ 双写 → CAP outbox 同事务（ADR-0006，0001 已记）。
- 按方式控制器合并（见 §1）。

### 延后
- payData/渠道凭证返回：供体 `UnifiedOrderController.cs:69-73` → B1。
- 商户验签/响应签名：供体 :51、:75 → P5 宿主硬化（TD-11）。
- 通道/费率选择：供体 :187-210 → M5（W2/W4）。
- 渠道 PreCheck：供体 :215 → B1。
- 订单分润生成：供体 :228 → S6/P3。

## 3. 结论

"创建只在自己库里处理"**符合既定方案**：与供体自身"先落库后渠道"的顺序对齐，渠道交互按 docs/03 §3（15 渠道全部未开始）与 docs/08 波次 intentional 延后到 B1；不是设计偏差。

## 4. 待确认（已列出，不猜）

- `ChannelNoticeController` doNotify 分支与 `ChannelRefundNoticeController` 未读 → B1 开工前补读补记。
- 供体 `QueryMchOrderAsync` 服务实现未读 → S3 开工前补读（契约已标）。

## 5. AI 度量

- 返工轮数：0
- 人工介入：1（用户质疑触发本对照）