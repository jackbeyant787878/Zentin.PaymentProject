using Zentin.Payment.Application.Params;

namespace Zentin.Payment.Application.LesPay
{
    public class LesPayIsvSubMchParams : IsvSubMchParams
    {
        /// <summary>
        /// Merchant number
        /// </summary>
        public string MerchantId { get; set; }

        /// <summary>
        /// Whether to disable credit cards (not disabled by default)
        /// </summary>
        public byte? LimitPay { get; set; }

        /// <summary>
        /// T0 trade flag
        /// Default 0; 0: d1 trade, 1: d0 trade
        /// </summary>
        public byte? T0 { get; set; }
    }
}
