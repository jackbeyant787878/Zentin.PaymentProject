using Newtonsoft.Json;
using Zentin.Payment.Common.Extensions;

namespace Zentin.Payment.Application.SxfPay
{
    /// <summary>
    /// Suixingpay configuration
    /// </summary>
    public class SxfPayIsvParams : IsvParams
    {
        /// <summary>
        /// Whether sandbox environment
        /// </summary>
        public byte? Sandbox { get; set; }

        /// <summary>
        /// Organization code
        /// </summary>
        public string OrgId { get; set; }

        /// <summary>
        /// Platform private key
        /// </summary>
        public string PrivateKey { get; set; }

        /// <summary>
        /// Platform public key
        /// </summary>
        public string PublicKey { get; set; }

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
            if (!string.IsNullOrWhiteSpace(PrivateKey))
            {
                PrivateKey = PrivateKey.Mask();
            }
            if (!string.IsNullOrWhiteSpace(PublicKey))
            {
                PublicKey = PublicKey.Mask();
            }
            return JsonConvert.SerializeObject(this);
        }
    }
}
