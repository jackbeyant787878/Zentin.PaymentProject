using Newtonsoft.Json;

namespace Zentin.Payment.Application.LklPay
{
    /// <summary>
    /// Lakala configuration
    /// </summary>
    public class LklPayIsvParams : IsvParams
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
        /// appId
        /// </summary>
        public string AppId { get; set; }

        /// <summary>
        /// Certificate serial number
        /// </summary>
        public string SerialNo { get; set; }

        /// <summary>
        /// Application private key certificate (.pem format)
        /// </summary>
        public string PrivateCert { get; set; }

        /// <summary>
        /// Lakala public key certificate (.cer format)
        /// </summary>
        public string PublicCert { get; set; }

        /// <summary>
        /// WeChat channel number [channel number the ISV applied for at WeChat via Haike]
        /// </summary>
        public string ChannelNoWx { get; set; }

        /// <summary>
        /// Alipay channel number [Alipay channel number (PID) the ISV applied for on its own]
        /// </summary>
        public string ChannelNoAli { get; set; }

        /// <summary>
        /// WeChat channel extension QR code URL
        /// </summary>
        public string WxOpenUrl { get; set; }

        /// <summary>
        /// Alipay channel extension QR code URL
        /// </summary>
        public string AliChannelExtUrl { get; set; }

        public override string DeSenData()
        {
            return JsonConvert.SerializeObject(this);
        }
    }
}
