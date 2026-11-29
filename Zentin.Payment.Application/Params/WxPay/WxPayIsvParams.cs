using Newtonsoft.Json;
using Zentin.Payment.Common.Extensions;

namespace Zentin.Payment.Application.WxPay
{
    /// <summary>
    /// WeChat official payment configuration params
    /// </summary>
    public class WxPayIsvParams : IsvParams
    {
        /// <summary>
        /// Application App ID
        /// </summary>
        public string AppId { get; set; }

        /// <summary>
        /// Application AppSecret
        /// </summary>
        public string AppSecret { get; set; }

        /// <summary>
        /// WeChat Pay merchant number
        /// </summary>
        public string MchId { get; set; }

        /// <summary>
        /// oauth2 URL
        /// </summary>
        public string Oauth2Url { get; set; }

        /// <summary>
        /// API key
        /// </summary>
        public string Key { get; set; }

        /// <summary>
        /// Signature type
        /// </summary>
        public string SignType { get; set; }

        /// <summary>
        /// WeChat Pay API version
        /// </summary>
        public string ApiVersion { get; set; }

        /// <summary>
        /// API V3 key
        /// </summary>
        public string ApiV3Key { get; set; }

        /// <summary>
        /// Serial number
        /// </summary>
        public string SerialNo { get; set; }

        /// <summary>
        /// API certificate (.p12 format)
        /// </summary>
        public string Cert { get; set; }

        /// <summary>
        /// Certificate file (.pem format)
        /// </summary>
        public string ApiClientCert { get; set; }

        /// <summary>
        /// Private key file (.pem format)
        /// </summary>
        public string ApiClientKey { get; set; }

        public override string DeSenData()
        {
            if (!string.IsNullOrWhiteSpace(AppSecret))
            {
                AppSecret = AppSecret.Mask();
            }
            if (!string.IsNullOrWhiteSpace(Key))
            {
                Key = Key.Mask();
            }
            if (!string.IsNullOrWhiteSpace(ApiV3Key))
            {
                ApiV3Key = ApiV3Key.Mask();
            }
            if (!string.IsNullOrWhiteSpace(SerialNo))
            {
                SerialNo = SerialNo.Mask();
            }
            return JsonConvert.SerializeObject(this);
        }
    }
}
