using Newtonsoft.Json;
using Zentin.Payment.Common.Extensions;

namespace Zentin.Payment.Application.Params.LcswPay
{
    public class LcswPayNormalMchParams : NormalMchParams
    {
        /// <summary>
        /// Whether sandbox environment
        /// </summary>
        public byte? Sandbox { get; set; }

        /// <summary>
        /// Merchant number
        /// </summary>
        public string MerchantNo { get; set; }

        /// <summary>
        /// Terminal number
        /// </summary>
        public string TerminalId { get; set; }

        /// <summary>
        /// Access token identifier
        /// </summary>
        public string AccessToken { get; set; }

        public override string DeSenData()
        {
            if (!string.IsNullOrWhiteSpace(AccessToken))
            {
                AccessToken = AccessToken.Mask();
            }
            return JsonConvert.SerializeObject(this);
        }
    }
}
