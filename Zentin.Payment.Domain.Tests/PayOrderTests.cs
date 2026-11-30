using Zentin.Payment.Domain.Entities.Order;
using Zentin.Payment.Domain.Enums;
using Zentin.Payment.Domain.Events;

namespace Zentin.Payment.Infrastructure.Tests
{
    [TestClass]
    public sealed class PayOrderTests
    {
        private static PayOrder CreateOrder(long amount = 10000) => PayOrder.Create(
            payOrderId: "P123456789",
            mchNo: "M1001",
            mchName: "Test Merchant",
            appId: "APP001",
            mchOrderNo: "MCH-ORDER-001",
            wayCode: "WX_NATIVE",
            wayType: "WX",
            amount: amount,
            mchFeeRate: 0.0055m,
            mchFeeAmount: 55,
            subject: "Test product",
            body: "Test product description",
            notifyUrl: "https://merchant.example.com/notify",
            expiredTime: DateTime.UtcNow.AddMinutes(30));

        [TestMethod]
        public void Create_initializes_state_and_guards()
        {
            var order = CreateOrder();

            Assert.AreEqual(PayOrderStatus.Created, order.State);
            Assert.IsFalse(order.NotifyState);
            Assert.AreEqual(RefundStatus.NoRefund, order.RefundState);
            Assert.AreEqual(0, order.RefundAmount);

            Assert.ThrowsExactly<ArgumentException>(() => CreateOrder(amount: 0));
            Assert.ThrowsExactly<ArgumentException>(() => PayOrder.Create(
                "P1", "M1001", "Merchant", "APP001", "MO1", "WX_NATIVE", "WX",
                100, 1.5m, 1, "s", "b", "https://n", DateTime.UtcNow));
            Assert.ThrowsExactly<ArgumentException>(() => PayOrder.Create(
                "P1", "M1001", "Merchant", "APP001", "MO1", "WX_NATIVE", "WX",
                100, -0.01m, 1, "s", "b", "https://n", DateTime.UtcNow));
            Assert.ThrowsExactly<ArgumentException>(() => PayOrder.Create(
                "P1", "M1001", "Merchant", "APP001", "MO1", "WX_NATIVE", "WX",
                100, 0.0055m, -1, "s", "b", "https://n", DateTime.UtcNow));
            Assert.ThrowsExactly<ArgumentException>(() => PayOrder.Create(
                "", "M1001", "Merchant", "APP001", "MO1", "WX_NATIVE", "WX",
                100, 0.0055m, 1, "s", "b", "https://n", DateTime.UtcNow));
        }

        [TestMethod]
        public void MarkPaying_requires_created_state()
        {
            var order = CreateOrder();
            order.MarkPaying("wxpay");

            Assert.AreEqual(PayOrderStatus.Paying, order.State);
            Assert.AreEqual("wxpay", order.IfCode);
            Assert.ThrowsExactly<InvalidOperationException>(() => order.MarkPaying("wxpay"));
        }

        [TestMethod]
        public void MarkSuccess_requires_paying_and_raises_paid_event()
        {
            var order = CreateOrder();
            Assert.ThrowsExactly<InvalidOperationException>(() => order.MarkSuccess("CH-001"));

            order.MarkPaying("wxpay");
            order.MarkSuccess("CH-001", channelUser: "openid-1", platformOrderNo: "PLAT-001");

            Assert.AreEqual(PayOrderStatus.Success, order.State);
            Assert.AreEqual("CH-001", order.ChannelOrderNo);
            Assert.AreEqual("openid-1", order.ChannelUser);
            Assert.AreEqual("PLAT-001", order.PlatformOrderNo);
            Assert.IsNotNull(order.SuccessTime);

            var paid = order.DomainEvents.OfType<PayOrderPaidDomainEvent>().Single();
            Assert.AreEqual(order.PayOrderId, paid.PayOrderId);
            Assert.AreEqual(order.Amount, paid.Amount);
        }

        [TestMethod]
        public void MarkSuccess_is_idempotent_on_duplicate_callback()
        {
            var order = CreateOrder();
            order.MarkPaying("wxpay");
            order.MarkSuccess("CH-001");
            order.ClearDomainEvents();

            order.MarkSuccess("CH-002");

            Assert.AreEqual("CH-001", order.ChannelOrderNo);
            Assert.IsFalse(order.DomainEvents.Any());
        }

        [TestMethod]
        public void MarkFail_requires_paying_and_is_idempotent()
        {
            var order = CreateOrder();
            Assert.ThrowsExactly<InvalidOperationException>(() => order.MarkFail("E01", "Insufficient balance"));

            order.MarkPaying("wxpay");
            order.MarkFail("E01", "Insufficient balance");

            Assert.AreEqual(PayOrderStatus.Failed, order.State);
            Assert.AreEqual("E01", order.ErrCode);

            order.MarkFail("E02", "Duplicate callback");
            Assert.AreEqual("E01", order.ErrCode);
        }

        [TestMethod]
        public void Close_only_allowed_before_payment_result()
        {
            var created = CreateOrder();
            created.Close("User cancelled");
            Assert.AreEqual(PayOrderStatus.Closed, created.State);
            created.Close("Duplicate close");

            var paying = CreateOrder();
            paying.MarkPaying("wxpay");
            paying.Close();
            Assert.AreEqual(PayOrderStatus.Closed, paying.State);

            var paid = CreateOrder();
            paid.MarkPaying("wxpay");
            paid.MarkSuccess("CH-001");
            Assert.ThrowsExactly<InvalidOperationException>(() => paid.Close());

            var failed = CreateOrder();
            failed.MarkPaying("wxpay");
            failed.MarkFail("E01", "Failed");
            Assert.ThrowsExactly<InvalidOperationException>(() => failed.Close());
        }

        [TestMethod]
        public void RecordRefund_enforces_cumulative_limit_and_full_refund_state()
        {
            var order = CreateOrder(amount: 10000);
            Assert.ThrowsExactly<InvalidOperationException>(() => order.RecordRefund(100));

            order.MarkPaying("wxpay");
            order.MarkSuccess("CH-001");

            Assert.ThrowsExactly<ArgumentException>(() => order.RecordRefund(0));
            Assert.ThrowsExactly<InvalidOperationException>(() => order.RecordRefund(10001));

            order.RecordRefund(4000);
            Assert.AreEqual(RefundStatus.Partial, order.RefundState);
            Assert.AreEqual(4000, order.RefundAmount);
            Assert.AreEqual(1, order.RefundTimes);
            Assert.AreEqual(PayOrderStatus.Success, order.State);

            Assert.ThrowsExactly<InvalidOperationException>(() => order.RecordRefund(6001));

            order.RecordRefund(6000);
            Assert.AreEqual(RefundStatus.Full, order.RefundState);
            Assert.AreEqual(PayOrderStatus.Refunded, order.State);
            Assert.AreEqual(10000, order.RefundAmount);
        }

        [TestMethod]
        public void RecordRefund_deducts_fee_amount_and_guards_negative_fee()
        {
            var order = CreateOrder(amount: 10000);
            order.MarkPaying("wxpay");
            order.MarkSuccess("CH-001");

            Assert.AreEqual(55, order.MchFeeAmount);
            order.RecordRefund(4000, refundFeeAmount: 20);
            Assert.AreEqual(35, order.MchFeeAmount);

            Assert.ThrowsExactly<ArgumentException>(() => order.RecordRefund(100, refundFeeAmount: -1));
        }

        [TestMethod]
        public void Create_copies_optional_merchant_fields()
        {
            var order = PayOrder.Create(
                "P123456789", "M1001", "Test Merchant", "APP001", "MCH-ORDER-001",
                "WX_NATIVE", "WX", 10000, 0.0055m, 55, "Test product", "Test product description",
                "https://merchant.example.com/notify", DateTime.UtcNow.AddMinutes(30),
                sellerRemark: "seller note", buyerRemark: "buyer note", qrcId: "QRC-001", divisionMode: 2);

            Assert.AreEqual("seller note", order.SellerRemark);
            Assert.AreEqual("buyer note", order.BuyerRemark);
            Assert.AreEqual("QRC-001", order.QrcId);
            Assert.AreEqual(2, order.DivisionMode);
        }

        [TestMethod]
        public void Create_allows_empty_notify_url()
        {
            // Donor UnifiedOrderRQ.cs:82: NotifyUrl has no [Required]; AbstractPayOrderController.cs:138 checks protocol only when non-empty
            var order = PayOrder.Create(
                "P123456789", "M1001", "Test Merchant", "APP001", "MCH-ORDER-001",
                "WX_NATIVE", "WX", 10000, 0.0055m, 55, "Test product", "Test product description",
                "", DateTime.UtcNow.AddMinutes(30));

            Assert.AreEqual(string.Empty, order.NotifyUrl);
        }

        [TestMethod]
        public void Create_rejects_out_of_range_division_mode()
        {
            // Donor UnifiedOrderRQ.cs:107: [Range(0, 2)]
            Assert.ThrowsExactly<ArgumentException>(() => PayOrder.Create(
                "P123456789", "M1001", "Test Merchant", "APP001", "MCH-ORDER-001",
                "WX_NATIVE", "WX", 10000, 0.0055m, 55, "Test product", "Test product description",
                "https://merchant.example.com/notify", DateTime.UtcNow.AddMinutes(30), divisionMode: 3));
        }
    }
}