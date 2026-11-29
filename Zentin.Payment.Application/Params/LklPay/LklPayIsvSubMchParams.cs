using Zentin.Payment.Application.Params;

namespace Zentin.Payment.Application.LklPay
{
    /// <summary>
    /// Lakala special merchant (ISV sub-merchant) params definition
    /// </summary>
    public class LklPayIsvSubMchParams : IsvSubMchParams
    {
        /// <summary>
        /// Merchant number
        /// </summary>
        public string MerchantNo { get; set; }

        /// <summary>
        /// Terminal number
        /// </summary>
        public string TermNo { get; set; }

        /// <summary>
        /// WeChat sub-merchant number (subMchId)
        /// </summary>
        public string SubMchId { get; set; }
    }
}
