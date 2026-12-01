using Zentin.Payment.Domain.Entities.Pay;
using static Zentin.Payment.Domain.Enums.Enums;
using Zentin.Payment.Domain.Events;

namespace Zentin.Payment.Infrastructure.Tests
{
    [TestClass]
    public sealed class TransferOrderTests
    {
        private static TransferOrder CreateOrder(long amount = 10000) => TransferOrder.Create(
            transferId: "T123456789",
            mchNo: "M1001",
            mchName: "Test Merchant",
            appId: "APP001",
            mchOrderNo: "MCH-TRANSFER-001",
            ifCode: "wxpay",
            entryType: "BANK_CARD",
            amount: amount,
            accountNo: "6222021234567890",
            notifyUrl: "https://merchant.example.com/notify",
            transferDesc: "Test transfer",
            accountName: "John Doe",
            bankName: "ICBC");

        [TestMethod]
        public void Create_initializes_state_and_guards()
        {
            var order = CreateOrder();

            Assert.AreEqual(TransferOrderStatus.Created, order.State);
            Assert.AreEqual("CNY", order.Currency);
            Assert.AreEqual(1, order.MchType);

            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => CreateOrder(amount: 0));
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => CreateOrder(amount: -1));
        }

        [TestMethod]
        public void MarkProcessing_requires_created_state()
        {
            var order = CreateOrder();
            order.MarkProcessing("CH-001");

            Assert.AreEqual(TransferOrderStatus.Processing, order.State);
            Assert.AreEqual("CH-001", order.ChannelOrderNo);
            Assert.ThrowsExactly<InvalidOperationException>(() => order.MarkProcessing("CH-002"));
        }

        [TestMethod]
        public void MarkSuccess_raises_event_and_is_idempotent()
        {
            var order = CreateOrder();
            order.MarkProcessing("CH-001");
            order.MarkSuccess();

            Assert.AreEqual(TransferOrderStatus.Success, order.State);
            Assert.IsNotNull(order.SuccessTime);
            Assert.IsInstanceOfType(order.DomainEvents.OfType<TransferSuccessDomainEvent>().Single(), typeof(TransferSuccessDomainEvent));

            order.ClearDomainEvents();
            order.MarkSuccess();
            Assert.IsFalse(order.DomainEvents.Any());
        }

        [TestMethod]
        public void MarkFailed_guards_and_is_idempotent()
        {
            var order = CreateOrder();
            order.MarkProcessing("CH-001");
            order.MarkFailed("E01", "Insufficient balance");

            Assert.AreEqual(TransferOrderStatus.Failed, order.State);
            Assert.AreEqual("E01", order.ErrCode);
            Assert.AreEqual("Insufficient balance", order.ErrMsg);

            order.MarkFailed("E02", "Duplicate callback");
            Assert.AreEqual("E01", order.ErrCode);
        }

        [TestMethod]
        public void Close_is_idempotent()
        {
            var created = CreateOrder();
            created.Close();
            Assert.AreEqual(TransferOrderStatus.Closed, created.State);
            created.Close();

            var processing = CreateOrder();
            processing.MarkProcessing("CH-001");
            processing.Close();
            Assert.AreEqual(TransferOrderStatus.Closed, processing.State);
        }

        [TestMethod]
        public void Create_allows_optional_fields()
        {
            var order = TransferOrder.Create(
                "T1", "M1001", "Merchant", "APP001", "MO1",
                "wxpay", "BANK_CARD", 10000, "6222021234567890",
                "", transferDesc: "", currency: "CNY", mchType: 2,
                accountName: "张三", bankName: "ICBC",
                clientIp: "192.168.1.1", channelExtra: "{\"key\":\"val\"}",
                extParam: "ref=123");

            Assert.AreEqual(string.Empty, order.NotifyUrl);
            Assert.AreEqual("张三", order.AccountName);
            Assert.AreEqual("192.168.1.1", order.ClientIp);
        }
    }
}