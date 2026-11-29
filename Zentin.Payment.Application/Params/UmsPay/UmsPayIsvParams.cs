using Newtonsoft.Json;
using Zentin.Payment.Common.Extensions;

namespace Zentin.Payment.Application.UmsPay
{
    /// <summary>
    /// Suixingpay configuration
    /// </summary>
    public class UmsPayIsvParams : IsvParams
    {
        /// <summary>
        /// Whether sandbox environment
        /// </summary>
        public byte? Sandbox { get; set; }

        /// <summary>
        /// Product ID, provided by ChinaUMS
        /// </summary>
        public string AppId { get; set; }

        /// <summary>
        /// Product key, provided by ChinaUMS
        /// </summary>
        public string AppKey { get; set; }

        public override string DeSenData()
        {
            if (!string.IsNullOrWhiteSpace(AppId))
            {
                AppId = AppId.Mask();
            }
            if (!string.IsNullOrWhiteSpace(AppKey))
            {
                AppKey = AppKey.Mask();
            }
            return JsonConvert.SerializeObject(this);
        }
    }
}
