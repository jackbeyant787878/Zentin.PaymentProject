using Newtonsoft.Json;
using Zentin.Payment.Application.Params;
using Zentin.Payment.Common.Extensions;

namespace Zentin.Payment.Application.WxPay
{
    /// <summary>
    /// WeChat oauth2 configuration params
    /// </summary>
    public class WxPayIsvSubMchOauth2Params : IsvSubMchOauth2Params
    {
        /// <summary>
        /// Choice of special merchant mini program payment redirect
        /// </summary>
        public byte? IsUseSubmchAccount { get; set; }
        /// <summary>
        /// Special merchant's mini program AppID
        /// </summary>
        public string LiteAppId { get; set; }
        /// <summary>
        /// Special merchant's mini program appSecret
        /// </summary>
        public string LiteAppSecret { get; set; }
        /// <summary>
        /// Special merchant's mini program original ID
        /// </summary>
        public string LiteGhid { get; set; }
        /// <summary>
        /// Special merchant's mini program version
        /// </summary>
        public string LiteEnv { get; set; }
        /// <summary>
        /// Special merchant's mini program path
        /// </summary>
        public string LitePagePath { get; set; }

        public override string DeSenData()
        {
            if (!string.IsNullOrWhiteSpace(LiteAppSecret))
            {
                LiteAppSecret = LiteAppSecret.Mask();
            }
            return JsonConvert.SerializeObject(this);
        }
    }
}
