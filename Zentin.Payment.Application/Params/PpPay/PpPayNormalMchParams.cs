using Newtonsoft.Json;
using Zentin.Payment.Common.Extensions;

namespace Zentin.Payment.Application.PpPay
{
    public class PpPayNormalMchParams : NormalMchParams
    {
        /**
         * Whether sandbox environment
         */
        public byte? Sandbox { get; set; }

        /**
         * clientId
         * Client ID
         */
        public string ClientId { get; set; }

        /**
         * secret
         * Secret key
         */
        public string Secret { get; set; }

        /**
         * Payment Webhook notification ID
         */
        public string NotifyWebhook { get; set; }

        /**
         * Refund Webhook notification ID
         */
        public string RefundWebhook { get; set; }

        public override string DeSenData()
        {
            if (!string.IsNullOrWhiteSpace(Secret))
            {
                Secret = Secret.Mask();
            }
            return JsonConvert.SerializeObject(this);
        }
    }
}
