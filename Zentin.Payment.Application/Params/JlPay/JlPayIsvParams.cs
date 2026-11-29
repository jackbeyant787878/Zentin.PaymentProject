using Newtonsoft.Json;
using Zentin.Payment.Common.Extensions;

namespace Zentin.Payment.Application.Params.JlPay
{
    /// <summary>
    /// Jialian configuration
    /// </summary>
    public class JlPayIsvParams : IsvParams
    {
        /// <summary>
        /// Whether sandbox environment
        /// </summary>
        public byte? Sandbox { get; set; }

        /// <summary>
        /// Organization code
        /// </summary>
        public string OrgCode { get; set; }

        /// <summary>
        /// WeChat channel extension QR code URL
        /// </summary>
        public string WxOpenUrl { get; set; }

        /// <summary>
        /// Alipay channel extension QR code URL
        /// </summary>
        public string AliChannelExtUrl { get; set; }

        /// <summary>
        /// Merchant private key
        /// </summary>
        public string RsaPrivateKey { get; set; }

        /// <summary>
        /// Jialian public key
        /// </summary>
        public string RsaPublicKey { get; set; }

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
            return JsonConvert.SerializeObject(this);
        }
    }
}
