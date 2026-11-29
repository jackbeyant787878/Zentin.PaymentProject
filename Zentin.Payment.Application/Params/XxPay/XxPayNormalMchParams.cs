using Newtonsoft.Json;
using Zentin.Payment.Common.Extensions;

namespace Zentin.Payment.Application.XxPay
{
    /// <summary>
    /// Xiaoxin Pay normal merchant params definition
    /// </summary>
    public class XxPayNormalMchParams : NormalMchParams
    {
        /// <summary>
        /// Merchant number
        /// </summary>
        public string MchId { get; set; }

        /// <summary>
        /// Private key
        /// </summary>
        public string Key { get; set; }

        /// <summary>
        /// Payment gateway URL
        /// </summary>
        public string PayUrl { get; set; }

        public override string DeSenData()
        {
            if (!string.IsNullOrWhiteSpace(Key))
            {
                Key = Key.Mask();
            }
            return JsonConvert.SerializeObject(this);
        }
    }
}
