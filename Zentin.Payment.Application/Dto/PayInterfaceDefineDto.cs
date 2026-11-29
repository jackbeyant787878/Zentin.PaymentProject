
using Newtonsoft.Json.Linq;
using Zentin.Payment.Application.Contracts;

namespace Zentin.Payment.Application.Dto
{
    /// <summary>
    /// Pay interface definition
    /// </summary>
    public class PayInterfaceDefineDto : ExtensibleDto
    {
        /// <summary>
        /// Interface code, all lowercase, e.g. wxpay alipay 
        /// </summary>
        public string IfCode { get; set; }

        /// <summary>
        /// Interface name
        /// </summary>
        public string IfName { get; set; }

        /// <summary>
        /// Whether normal merchant mode is supported: 0-no, 1-yes
        /// </summary>
        public byte IsMchMode { get; set; }

        /// <summary>
        /// Whether ISV sub-merchant mode is supported: 0-no, 1-yes
        /// </summary>
        public byte IsIsvMode { get; set; }

        /// <summary>
        /// Payment parameter config page type: 1-JSON rendering, 2-custom
        /// </summary>
        public byte ConfigPageType { get; set; }

        /// <summary>
        /// Whether applyment is supported: 0-no, 1-yes
        /// </summary>
        public byte IsSupportApplyment { get; set; }

        /// <summary>
        /// Whether applyment is enabled: 0-off, 1-on
        /// </summary>
        public byte IsOpenApplyment { get; set; }

        /// <summary>
        /// Whether bill checking is supported: 0-no, 1-yes
        /// </summary>
        public byte IsSupportCheckBill { get; set; }

        /// <summary>
        /// Whether bill checking is enabled: 0-off, 1-on
        /// </summary>
        public byte IsOpenCheckBill { get; set; }

        /// <summary>
        /// Whether withdrawal is supported: 0-no, 1-yes
        /// </summary>
        public byte IsSupportCashout { get; set; }

        /// <summary>
        /// Whether withdrawal is enabled: 0-off, 1-on
        /// </summary>
        public byte IsOpenCashout { get; set; }

        /// <summary>
        /// ISV interface config definition, JSON string
        /// </summary>
        public string IsvParams { get; set; }

        /// <summary>
        /// Merchant interface config definition, JSON string
        /// </summary>
        public string MchParams { get; set; }

        /// <summary>
        /// Special merchant interface config definition, JSON string
        /// </summary>
        public string IsvsubMchParams { get; set; }

        /// <summary>
        /// Normal merchant interface config definition, JSON string
        /// </summary>
        public string NormalMchParams { get; set; }

        /// <summary>
        /// Supported pay ways ["wxpay_jsapi", "wxpay_bar"]
        /// </summary>
        public JArray WayCodes { get; set; }

        /// <summary>
        /// UI display: card icon
        /// </summary>
        public string Icon { get; set; }

        /// <summary>
        /// UI display: card background color
        /// </summary>
        public string BgColor { get; set; }

        /// <summary>
        /// State: 0-disabled, 1-enabled
        /// </summary>
        public byte State { get; set; }

        /// <summary>
        /// Remark
        /// </summary>
        public string Remark { get; set; }

        /// <summary>
        /// Created time
        /// </summary>
        public DateTime? CreatedAt { get; set; }

        /// <summary>
        /// Updated time
        /// </summary>
        public DateTime? UpdatedAt { get; set; }
    }
}
