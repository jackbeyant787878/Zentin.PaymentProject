using Newtonsoft.Json;
using Zentin.Payment.Application.Params;
using Zentin.Payment.Common.Extensions;

namespace Zentin.Payment.Application.AliPay
{
    /// <summary>
    /// Alipay oauth2 configuration params
    /// </summary>
    public class AliPayIsvSubMchOauth2Params : IsvSubMchOauth2Params
    {
        /// <summary>
        /// Choice of special merchant mini program payment redirect
        /// </summary>
        public byte? IsUseSubmchAccount { get; set; }

        /// <summary>
        /// Mini program params configuration
        /// </summary>
        public AliLiteParams LiteParams { get; set; }

        public override string DeSenData()
        {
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
