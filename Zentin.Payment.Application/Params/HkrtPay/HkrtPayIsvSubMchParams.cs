using Zentin.Payment.Application.Params;

namespace Zentin.Payment.Application.HkrtPay
{
    public class HkrtPayIsvSubMchParams : IsvSubMchParams
    {
        /// <summary>
        /// Merchant number
        /// </summary>
        public string MerchNo { get; set; }
    }
}
