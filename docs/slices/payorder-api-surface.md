# Slice: PayOrder API 面补全（UnifiedOrder / QueryOrder / CloseOrder）

绑定 skill：add-domain-slice（S1 补全，非新聚合）

- 日期：2026-11-30
- 供体基线：`D:\Projects\agpayplus` @ `ba61fea9`（只读），路径相对 `aspnet-core/src/`
- 范围：补齐 `UnifiedOrderController` / `QueryOrderController` / `CloseOrderController` 中**不依赖渠道与 M5 配置**的语义缺口。渠道交互（PreCheck/PayAsync/渠道关单/payData）仍按 ADR-0007 延后 B1；通道/费率/商户上下文校验延后 M5。
- 无新聚合、无新领域事件、无 outbox 变更、**无 EF schema 变更**。

## 供体证据

| 行为 | 证据 |
| --- | --- |
| NotifyUrl 可选（无 [Required]，仅非空时校验协议） | `Components.Third/RQRS/PayOrder/UnifiedOrderRQ.cs:82`；`Payment.Api/Controllers/PayOrder/AbstractPayOrderController.cs:138-141` |
| ReturnUrl 可选，非空时仅 http/https | `AbstractPayOrderController.cs:142-145` |
| Currency 必填且仅 CNY | `UnifiedOrderRQ.cs:38-40` |
| ExpiredTime = 相对秒数，缺省 now+2h | `UnifiedOrderRQ.cs:90-92`；`AbstractPayOrderController.cs:344-352` |
| SellerRemark/BuyerRemark/QrcId 可选透传 | `UnifiedOrderRQ.cs:60-77`；`AbstractPayOrderController.cs:305,330-331` |
| DivisionMode 可选 0-2，缺省 0 | `UnifiedOrderRQ.cs:105-108`；`AbstractPayOrderController.cs:339-340` |
| ClientIp 缺省取请求 IP | `AbstractPayOrderController.cs:327` |
| 查单：mchOrderNo/payOrderId 二选一 + mchNo 隔离 | `QueryOrderController.cs:39-48`；`Application/Services/PayOrderService.cs:62-66`（mchNo AND (id OR mchOrderNo)） |
| 关单：二选一 + mchNo 隔离 | `CloseOrderController.cs:53-62` |
| 关单状态守卫 INIT/ING | `CloseOrderController.cs:64-67`（聚合已对齐，见 0001） |
| INIT 直接本地关单；ING 需渠道关单成功后关 | `CloseOrderController.cs:72-77,84-115`（渠道段延后 B1） |

## 命令/查询变更

| 名称 | 变更 | 权限码 |
| --- | --- | --- |
| `CreatePayOrderCommand` | `NotifyUrl` 改可选；`ExpiredTime` 改可选（绝对时间，保留为扩展）；新增 `ExpiredSeconds`(int?)、`Currency`(仅 CNY)、`SellerRemark`、`BuyerRemark`、`QrcId`、`DivisionMode`(0-2) | pay:order:create |
| `GetPayOrderQuery` | `(string MchNo, string? PayOrderId = null, string? MchOrderNo = null)` 二选一 + 隔离 | pay:order:query |
| `ClosePayOrderCommand` | `(string MchNo, string? PayOrderId = null, string? MchOrderNo = null, string? Reason = null)` 二选一 + 隔离 | pay:order:close |

## API 端点

| 端点 | 说明 |
| --- | --- |
| `GET /api/payorders/{id}?mchNo=` | 原端点加 mchNo（**破坏性变更**，集成测试同步更新） |
| `GET /api/payorders/by-mchorderno?mchNo=&mchOrderNo=` | 新增，对齐供体二选一 |
| `POST /api/payorders/{id}/close?mchNo=` | 原端点加 mchNo |
| `POST /api/payorders/close-by-mchorderno` | 新增，body `{mchNo, mchOrderNo, reason?}` |
| `POST /api/payorders` | ClientIp 缺省取 `HttpContext.Connection.RemoteIpAddress` |

## 校验规则

1. NotifyUrl/ReturnUrl：空放行；非空必须绝对 http/https（供体 :138-145）。
2. ExpiredTime 提供时 > UtcNow；ExpiredSeconds 提供时 > 0；两者都缺省 → UtcNow+2h（供体 :351）。
3. Currency 提供时仅 "CNY"（供体 RQ:39）；缺省 "CNY"。
4. DivisionMode 提供时 0-2（供体 RQ:107）；缺省 0。
5. 查单/关单：PayOrderId 与 MchOrderNo 不可同时为空（供体 :39-42 / :53-56）；跨商户访问按"不存在"处理（供体 QueryMchOrderAsync 语义）。

## 状态迁移

无新增。关单守卫沿用 `PayOrder.Close`（Created/Paying，幂等）。

## 幂等键

沿用 `(MchNo, MchOrderNo)` 唯一索引；本轮不新增。

## 领域事件

无新增。

## 表映射

无 schema 变更。`NotifyUrl` 列保持 `IsRequired + HasDefaultValue("")`：供体存 null，Zentin 以空串哨兵表示"未提供"（S2 消费端已按空 NotifyUrl 跳过通知）。

## 与供体的差异

| 差异 | 原因 |
| --- | --- |
| NotifyUrl 空值存 "" 而非 null | 避免迁移；消费端语义等价 |
| 保留绝对 ExpiredTime 作为扩展入参 | REST 契约兼容已落地测试；供体仅相对秒 |
| 二选一拆为两个 REST 端点（id 路由 / by-mchorderno） | 与 S3 退款查询面一致 |
| ING 关单暂不触渠道 | ADR-0007；B1 渠道关单接入 |
| ChannelExtra 建单不落库 | 供体自身已注释掉该赋值（:332），不移植 |
| ChannelUser 建单不取 | 供体来自渠道 bizRQ.GetChannelUserId()（RQ:261），B1 |
| AUTO_BAR 条码分类 + PayWay 存在性校验 | 依赖 M5 PayWay 读取路径（供体 UnifiedOrderController.cs:89-98） |
| QR_CASHIER 预下单分支 | P2 收银台切片（供体 :158-184） |
| 商户/应用/通道上下文、费率选择、分润生成 | M5 / P3（0001 §3 已记） |

## 测试清单

- [x] Domain：Create 透传 sellerRemark/buyerRemark/qrcId/currency/divisionMode；空 NotifyUrl 放行；DivisionMode 越界拒绝
- [x] 集成：按商户单号查单；跨商户查单/关单 404；按商户单号关单；缺省过期 ≈ +2h；非法 ReturnUrl 400；无 NotifyUrl 建单成功；可选字段落库
- [x] 既有集成测试更新 mchNo 参数后全绿

## 验证证据（2026-11-30）

```
dotnet build Zentin.Payment.slnx --nologo -v q   → 0 错误
dotnet test（非 broker 过滤）                    → 51/51
dotnet test（全量）                              → 75 总计 / 62 通过 / 13 失败
```

13 个失败全部为 MchNotifyConsumerIntegrationTests(3) + RefundOrderApiIntegrationTests(10) 的 RabbitMQ 127.0.0.1:5672 连接拒绝（本地 broker 未启动，与本轮改动前同一集合，无回归）；PayOrderApiIntegrationTests 11/11 本地通过（outbox 断言只依赖 DB）。

返工轮数：1（测试自身缺陷：默认过期用例误用了带 expiredTime 的建单 helper，修正后绿）；人工介入：0。