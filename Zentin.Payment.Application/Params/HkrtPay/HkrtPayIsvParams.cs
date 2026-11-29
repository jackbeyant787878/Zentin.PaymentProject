using Newtonsoft.Json;
using Zentin.Payment.Common.Extensions;

namespace Zentin.Payment.Application.HkrtPay
{
    /// <summary>
    /// Haike Rongtong configuration
    /// </summary>
    public class HkrtPayIsvParams : IsvParams
    {
        /// <summary>
        /// Whether sandbox environment
        /// </summary>
        public byte? Sandbox { get; set; }

        /// <summary>
        /// ISV number
        /// </summary>
        public string AgentNo { get; set; }

        /// <summary>
        /// ISV identifier for accessing the SaaS platform, used by the API.
        /// </summary>
        public string AccessId { get; set; }

        /// <summary>
        /// ISV access secret key, used for API signature.
        /// </summary>
        public string AccessKey { get; set; }

        /// <summary>
        /// ISV transfer key
        /// </summary>
        public string TransferKey { get; set; }

        /// <summary>
        /// WeChat channel number [channel number the ISV applied for at WeChat via Haike]
        /// </summary>
        public string ChannelNoWx { get; set; }

        /// <summary>
        /// Alipay channel number [Alipay channel number (PID) the ISV applied for on its own]
        /// </summary>
        public string ChannelNoAli { get; set; }

        public override string DeSenData()
        {
            if (!string.IsNullOrWhiteSpace(AccessKey))
            {
                AccessKey = AccessKey.Mask();
            }
            if (!string.IsNullOrWhiteSpace(TransferKey))
            {
                TransferKey = TransferKey.Mask();
            }
            return JsonConvert.SerializeObject(this);
        }
    }
}
