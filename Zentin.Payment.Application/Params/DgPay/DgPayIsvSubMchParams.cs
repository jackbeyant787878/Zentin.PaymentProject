

using Zentin.Payment.Application.Params;

namespace Zentin.Payment.Application.DgPay
{
    /// <summary>
    /// Dougong special merchant (ISV sub-merchant) params definition
    /// </summary>
    public class DgPayIsvSubMchParams : IsvSubMchParams
    {
        /// <summary>
        /// Huifu customer Id
        /// </summary>
        public string HuifuId { get; set; }
    }
}
