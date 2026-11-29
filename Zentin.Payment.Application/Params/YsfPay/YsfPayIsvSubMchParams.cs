using Zentin.Payment.Application.Params;

namespace Zentin.Payment.Application.YsfPay
{
    /// <summary>
    /// UnionPay QuickPass configuration
    /// </summary>
    public class YsfPayIsvSubMchParams : IsvSubMchParams
    {
        /// <summary>
        /// Merchant number
        /// </summary>
        public string MerId { get; set; }
    }
}
