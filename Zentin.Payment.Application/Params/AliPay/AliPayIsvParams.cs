using Newtonsoft.Json;
using Zentin.Payment.Common.Extensions;

namespace Zentin.Payment.Application.AliPay
{
    /// <summary>
    /// Alipay ISV params definition
    /// </summary>
    public class AliPayIsvParams : IsvParams
    {
        /// <summary>
        /// Whether sandbox environment
        /// </summary>
        public byte? Sandbox { get; set; }

        /// <summary>
        /// pid
        /// </summary>
        public string Pid { get; set; }

        /// <summary>
        /// appId
        /// </summary>
        public string AppId { get; set; }

        /// <summary>
        /// privateKey
        /// </summary>
        public string PrivateKey { get; set; }

        /// <summary>
        /// alipayPublicKey
        /// </summary>
        public string AlipayPublicKey { get; set; }

        /// <summary>
        /// Signature type
        /// </summary>
        public string SignType { get; set; }

        /// <summary>
        /// Whether to use certificate mode
        /// </summary>
        public byte? UseCert { get; set; }

        /// <summary>
        /// App certificate
        /// </summary>
        public string AppPublicCert { get; set; }

        /// <summary>
        /// Alipay public key certificate (.crt format)
        /// </summary>
        public string AlipayPublicCert { get; set; }

        /// <summary>
        /// Alipay root certificate
        /// </summary>
        public string AlipayRootCert { get; set; }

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
            return JsonConvert.SerializeObject(this);
        }
    }
}
