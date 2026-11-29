using Newtonsoft.Json;
using Zentin.Payment.Common.Extensions;

namespace Zentin.Payment.Application.AliPay
{
    /// <summary>
    /// Alipay ISV oauth2 params definition
    /// </summary>
    public class AliPayNormalMchOauth2Params : NormalMchOauth2Params
    {
        /// <summary>
        /// Environment configuration
        /// </summary>
        public byte? Sandbox { get; set; }

        /// <summary>
        /// Partner ID (PID)
        /// </summary>
        public string Pid { get; set; }

        /// <summary>
        /// Application AppID
        /// </summary>
        public string AppId { get; set; }

        /// <summary>
        /// Application private key
        /// </summary>
        public string PrivateKey { get; set; }

        /// <summary>
        /// Alipay public key
        /// </summary>
        public string AlipayPublicKey { get; set; }

        /// <summary>
        /// API signature type (RSA2 recommended)
        /// </summary>
        public string SignType { get; set; }

        /// <summary>
        /// Whether to use certificate mode
        /// </summary>
        public byte? UseCert { get; set; }

        /// <summary>
        /// Application public key certificate (.crt format)
        /// </summary>
        public string AppPublicCert { get; set; }

        /// <summary>
        /// Alipay public key certificate (.crt format)
        /// </summary>
        public string AlipayPublicCert { get; set; }

        /// <summary>
        /// Alipay root certificate (.crt format)
        /// </summary>
        public string AlipayRootCert { get; set; }

        /// <summary>
        /// Mini program params configuration
        /// </summary>
        public AliLiteParams LiteParams { get; set; }

        public override string DeSenData()
        {
            if (!string.IsNullOrWhiteSpace(PrivateKey))
            {
                PrivateKey = PrivateKey.Mask();
            }
            if (!string.IsNullOrWhiteSpace(AlipayPublicKey))
            {
                AlipayPublicKey = AlipayPublicKey.Mask();
            }
            if (!string.IsNullOrWhiteSpace(LiteParams?.PrivateKey))
            {
                LiteParams.PrivateKey = LiteParams.PrivateKey.Mask();
            }
            if (!string.IsNullOrWhiteSpace(LiteParams?.AlipayPublicKey))
            {
                LiteParams.AlipayPublicKey = LiteParams.AlipayPublicKey.Mask();
            }
            return JsonConvert.SerializeObject(this);
        }
    }
}
