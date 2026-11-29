using Zentin.Payment.Application.Params;

namespace Zentin.Payment.Application.YsePay
{
    /// <summary>
    /// Ysepay special merchant (ISV sub-merchant) params definition
    /// </summary>
    public class YsePayIsvSubMchParams : IsvSubMchParams
    {
        /// <summary>
        /// Payee merchant number
        /// </summary>
        public string SellerId { get; set; }

        /// <summary>
        /// Merchant name corresponding to the payee merchant number
        /// </summary>
        public string SellerName { get; set; }
    }
}
