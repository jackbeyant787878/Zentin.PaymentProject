using Zentin.Payment.Domain.Entities.Pay;

namespace Zentin.Payment.Infrastructure.Tests
{
    [TestClass]
    public sealed class PayWayTests
    {
        [TestMethod]
        public void Create_initializes_correctly()
        {
            var entity = PayWay.Create("WX_JSAPI", "WeChat JSAPI", "WECHAT");

            Assert.AreEqual("WX_JSAPI", entity.WayCode);
            Assert.AreEqual("WeChat JSAPI", entity.WayName);
            Assert.AreEqual("WECHAT", entity.WayType);
            Assert.IsTrue(entity.State);
        }

        [TestMethod]
        public void Create_rejects_empty_way_code()
        {
            Assert.ThrowsExactly<ArgumentException>(() => PayWay.Create("", "WeChat JSAPI", "WECHAT"));
        }

        [TestMethod]
        public void UpdateInfo_changes_name_and_type()
        {
            var entity = PayWay.Create("WX_JSAPI", "WeChat JSAPI", "WECHAT");
            entity.UpdateInfo("WeChat JSAPI V2", "WECHAT");

            Assert.AreEqual("WeChat JSAPI V2", entity.WayName);
            Assert.AreEqual("WECHAT", entity.WayType);
        }

        [TestMethod]
        public void Enable_disable_toggles_state()
        {
            var entity = PayWay.Create("WX_JSAPI", "WeChat JSAPI", "WECHAT");
            entity.Disable();
            Assert.IsFalse(entity.State);
            entity.Enable();
            Assert.IsTrue(entity.State);
        }
    }
}