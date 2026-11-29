using Newtonsoft.Json;
using Zentin.Payment.Common.Extensions;

namespace Zentin.Payment.Application.WxPay
{
    /// <summary>
    /// WeChat ISV oauth2 params definition
    /// </summary>
    public class WxPayIsvOauth2Params : IsvOauth2Params
    {
        /// <summary>
        /// ISV's official account AppId
        /// </summary>
        public string AppId { get; set; }

        /// <summary>
        /// ISV's official account AppSecret
        /// </summary>
        public string AppSecret { get; set; }

        /// <summary>
        /// Oauth2 URL (leave empty to use the official one)
        /// </summary>
        public string Oauth2Url { get; set; }

        /// <summary>
        /// ISV's mini program AppID
        /// </summary>
        public string LiteAppId { get; set; }

        /// <summary>
        /// ISV's mini program AppSecret
        /// </summary>
        public string LiteAppSecret { get; set; }

        /// <summary>
        /// ISV's mini program original ID
        /// </summary>
        public string LiteGhid { get; set; }

        /// <summary>
        /// ISV's mini program version
        /// </summary>
        public string LiteEnv { get; set; }

        /// <summary>
        /// ISV's mini program path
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
