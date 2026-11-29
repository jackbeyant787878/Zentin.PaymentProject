using Newtonsoft.Json;
using Zentin.Payment.Common.Extensions;

namespace Zentin.Payment.Application.YsfPay
{
    /// <summary>
    /// UnionPay QuickPass configuration
    /// </summary>
    public class YsfPayIsvParams : IsvParams
    {
        /// <summary>
        /// Whether sandbox environment
        /// </summary>
        public byte? Sandbox { get; set; }

        /// <summary>
        /// serProvId
        /// </summary>
        public string SerProvId { get; set; }

        /// <summary>
        /// isvPrivateCertFile certificate
        /// </summary>
        public string IsvPrivateCertFile { get; set; }

        /// <summary>
        /// isvPrivateCertPwd
        /// </summary>
        public string IsvPrivateCertPwd { get; set; }

        /// <summary>
        /// ysfpayPublicKey
        /// </summary>
        public string YsfpayPublicKey { get; set; }

        /// <summary>
        /// acqOrgCodeList acquiring organization code
        /// </summary>
        public string AcqOrgCode;

        public override string DeSenData()
        {
            if (!string.IsNullOrWhiteSpace(IsvPrivateCertPwd))
            {
                IsvPrivateCertPwd = IsvPrivateCertPwd.Mask();
            }
            if (!string.IsNullOrWhiteSpace(YsfpayPublicKey))
            {
                YsfpayPublicKey = YsfpayPublicKey.Mask();
            }
            return JsonConvert.SerializeObject(this);
        }
    }
}
