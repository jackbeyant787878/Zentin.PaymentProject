using Newtonsoft.Json;
using Zentin.Payment.Common.Extensions;

namespace Zentin.Payment.Application.WxPay
{
    /// <summary>
    /// WeChat oauth2 configuration params
    /// </summary>
    public class WxPayNormalMchOauth2Params : NormalMchOauth2Params
    {
        /// <summary>
        /// Merchant's official account AppId
        /// </summary>
        public string AppId { get; set; }
        /// <summary>
        /// Merchant's official account AppSecret
        /// </summary>
        public string AppSecret { get; set; }
        /// <summary>
        /// oauth2 URL (leave empty to use the official one)
        /// </summary>
        public string Oauth2Url { get; set; }
        /// <summary>
        /// Merchant's mini program AppID
        /// </summary>
        public string LiteAppId { get; set; }
        /// <summary>
        /// Merchant's mini program appSecret
        /// </summary>
        public string LiteAppSecret { get; set; }
        /// <summary>
        /// Merchant's mini program original ID
        /// </summary>
        public string LiteGhid { get; set; }
        /// <summary>
        /// Merchant's mini program version
        /// </summary>
        public string LiteEnv { get; set; }
        /// <summary>
        /// Merchant's mini program path
        /// </summary>
        public string LitePagePath { get; set; }

        public override string DeSenData()
        {
            if (!string.IsNullOrWhiteSpace(AppSecret))
            {
                AppSecret = AppSecret.Mask();
            }
            if (!string.IsNullOrWhiteSpace(LiteAppSecret))
            {
                LiteAppSecret = LiteAppSecret.Mask();
            }
            return JsonConvert.SerializeObject(this);
        }
    }
}
