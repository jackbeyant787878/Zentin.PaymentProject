using Zentin.Payment.Application.Params;

namespace Zentin.Payment.Application.WxPay
{
    /// <summary>
    /// WeChat official payment configuration params
    /// </summary>
    public class WxPayIsvSubMchParams : IsvSubMchParams
    {
        /// <summary>
        /// Sub-merchant ID
        /// </summary>
        public string SubMchId { get; set; }

        /// <summary>
        /// Sub-account AppId
        /// </summary>
        public string SubMchAppId { get; set; }
    }
}
