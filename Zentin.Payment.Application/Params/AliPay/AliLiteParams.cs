namespace Zentin.Payment.Application.AliPay
{
    /// <summary>
    /// Mini program params configuration
    /// </summary>
    public class AliLiteParams
    {
        /// <summary>
        /// Environment configuration
        /// </summary>
        public byte? Sandbox { get; set; }

        /// <summary>
        /// Mini program page path
        /// </summary>
        public string PagePath { get; set; }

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
        public string AlipayPublicKey { get; set; }

        /// <summary>
        /// Alipay public key
        /// </summary>
        public string PrivateKey { get; set; }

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
    }
}
