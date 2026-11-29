using Zentin.Payment.Application.Params;

namespace Zentin.Payment.Application.UmsPay
{
    public class UmsPayIsvSubMchParams : IsvSubMchParams
    {
        /// <summary>
        /// Merchant number
        /// </summary>
        public string Mid { get; set; }

        /// <summary>
        /// Terminal number
        /// </summary>
        public string Tid { get; set; }
    }
}
