using Newtonsoft.Json;
using Zentin.Payment.Common.Extensions;

namespace Zentin.Payment.Application.DgPay
{
    /// <summary>
    /// Dougong normal merchant params definition
    /// </summary>
    public class DgPayNormalMchParams : NormalMchParams
    {
        /// <summary>
        /// Huifu customer Id
        /// </summary>
        public string HuifuId { get; set; }

        /// <summary>
        /// Assigned product number
        /// </summary>
        public string ProductId { get; set; }

        /// <summary>
        /// Merchant private key
        /// </summary>
        public string RsaPrivateKey { get; set; }

        /// <summary>
        /// Dougong public key
        /// </summary>
        public string RsaPublicKey { get; set; }

        public override string DeSenData()
        {
            if (!string.IsNullOrWhiteSpace(RsaPrivateKey))
            {
                RsaPrivateKey = RsaPrivateKey.Mask();
            }
            if (!string.IsNullOrWhiteSpace(RsaPublicKey))
            {
                RsaPublicKey = RsaPublicKey.Mask();
            }
            return JsonConvert.SerializeObject(this);
        }
    }
}
