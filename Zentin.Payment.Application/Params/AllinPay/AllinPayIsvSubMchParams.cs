using Zentin.Payment.Application.Params;

namespace Zentin.Payment.Application.AllinPay
{
    public class AllinPayIsvSubMchParams : IsvSubMchParams
    {
        /// <summary>
        /// Merchant number
        /// </summary>
        public string Cusid { get; set; }

        /// <summary>
        /// Merchant terminal number (unique within the merchant)
        /// </summary>
        public string MchTrmNo { get; set; }
    }
}
