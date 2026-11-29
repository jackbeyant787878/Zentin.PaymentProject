using Newtonsoft.Json;
using Zentin.Payment.Common.Extensions;

namespace Zentin.Payment.Application.DgPay
{
    /// <summary>
    /// Dougong configuration
    /// </summary>
    public class DgPayIsvParams : IsvParams
    {
        /// <summary>
        /// Merchant settlement cycle
        /// </summary>
        public string SettleCycle { get; set; }

        /// <summary>
        /// D1 settlement fee rate (value between 0.00 and 100.00)
        /// </summary>
        public decimal SettleFee { get; set; }

        /// <summary>
        /// Merchant manual cash withdrawal
        /// </summary>
        public string MchSettManual { get; set; }

        /// <summary>
        /// Cash withdrawal fee rate (value between 0.00 and 100.00)
        /// </summary>
        public decimal CashFee { get; set; }

        /// <summary>
        /// Assigned product number
        /// </summary>
        public string ProductId { get; set; }

        /// <summary>
        /// Assigned system number
        /// </summary>
        public string SysId { get; set; }

        /// <summary>
        /// WeChat channel extension QR code URL
        /// </summary>
        public string WxOpenUrl { get; set; }

        /// <summary>
        /// Alipay channel extension QR code URL
        /// </summary>
        public string AliChannelExtUrl { get; set; }

        /// <summary>
        /// [Electronic agreement] Agreement template number
        /// </summary>
        public string AgreementModel { get; set; }

        /// <summary>
        /// [Electronic agreement] Agreement template name
        /// </summary>
        public string AgreementName { get; set; }

        /// <summary>
        /// Merchant private key
        /// </summary>
        public string RsaPrivateKey { get; set; }

        /// <summary>
        /// Dougong public key
        /// </summary>
        public string RsaPublicKey { get; set; }

        /// <summary>
        /// Webhook terminal secret key (required for smart POS)
        /// </summary>
        public string WebhookPrivateKey { get; set; }

        /// <summary>
        /// Smart POS public key (required for smart POS)
        /// </summary>
        public string PosPublicKey { get; set; }

        /// <summary>
        /// WeChat channel number [channel number the ISV applied for at WeChat via Haike]
        /// </summary>
        public string ChannelNoWx { get; set; }

        /// <summary>
        /// Alipay channel number [Alipay channel number (PID) the ISV applied for on its own]
        /// </summary>
        public string ChannelNoAli { get; set; }

        public override string DeSenData()
        {
            if (!string.IsNullOrWhiteSpace(RsaPrivateKey))
            {
                RsaPrivateKey = RsaPrivateKey.Mask();
            }
            if (!string.IsNullOrWhiteSpace(RsaPublicKey))
            {
                RsaPublicKey = RsaPublicKey.Mask();
            }
            if (!string.IsNullOrWhiteSpace(WebhookPrivateKey))
            {
                WebhookPrivateKey = WebhookPrivateKey.Mask();
            }
            if (!string.IsNullOrWhiteSpace(PosPublicKey))
            {
                PosPublicKey = PosPublicKey.Mask();
            }
            return JsonConvert.SerializeObject(this);
        }
    }
}
