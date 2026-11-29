using Zentin.Payment.Common.Extensions;
using Newtonsoft.Json;

namespace Zentin.Payment.Application.YsePay
{
    /// <summary>
    /// Ysepay configuration
    /// </summary>
    public class YsePayIsvParams : IsvParams
    {
        /// <summary>
        /// Initiating merchant number (ISV merchant number)
        /// </summary>
        public string PartnerId { get; set; }

        /// <summary>
        /// Business code
        /// </summary>
        public string BusinessCode { get; set; }

        /// <summary>
        /// Private key password
        /// </summary>
        public string PrivateKeyPassword { get; set; }

        /// <summary>
        /// Private key certificate (.pfx/.sm2)
        /// </summary>
        public string PrivateKeyFile { get; set; }

        /// <summary>
        /// Ysepay public key certificate (.cer format)
        /// </summary>
        public string PublicKeyFile { get; set; }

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
            if (!string.IsNullOrWhiteSpace(PrivateKeyPassword))
            {
                PrivateKeyPassword = PrivateKeyPassword.Mask();
            }
            return JsonConvert.SerializeObject(this);
        }
    }
}
