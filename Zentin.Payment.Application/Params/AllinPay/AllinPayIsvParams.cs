using Newtonsoft.Json;
using Zentin.Payment.Common.Extensions;

namespace Zentin.Payment.Application.AllinPay
{
    /// <summary>
    /// Allinpay configuration
    /// </summary>
    public class AllinPayIsvParams : IsvParams
    {
        /// <summary>
        /// Whether sandbox environment
        /// </summary>
        public byte? Sandbox { get; set; }

        /// <summary>
        /// Signature type
        /// </summary>
        public string SignType { get; set; }

        /// <summary>
        /// Organization code
        /// </summary>
        public string Orgid { get; set; }

        /// <summary>
        /// appId
        /// </summary>
        public string AppId { get; set; }

        /// <summary>
        /// Extender (merchant applyment)
        /// </summary>
        public string ExpandUser { get; set; }

        /// <summary>
        /// Application private key
        /// </summary>
        public string PrivateKey { get; set; }

        /// <summary>
        /// Allinpay public key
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
