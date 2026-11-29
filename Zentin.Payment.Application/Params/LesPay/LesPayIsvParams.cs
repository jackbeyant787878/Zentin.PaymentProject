using Newtonsoft.Json;
using Zentin.Payment.Common.Extensions;

namespace Zentin.Payment.Application.LesPay
{
    /// <summary>
    /// Leshua configuration
    /// </summary>
    public class LesPayIsvParams : IsvParams
    {
        /// <summary>
        /// Whether sandbox environment
        /// </summary>
        public byte? Sandbox { get; set; }

        /// <summary>
        /// ISV number
        /// </summary>
        public string AgentId { get; set; }

        /// <summary>
        /// Trade private key
        /// </summary>
        public string TradeKey { get; set; }

        /// <summary>
        /// Async notification callback key
        /// </summary>
        public string NoticeKey { get; set; }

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
            if (!string.IsNullOrWhiteSpace(TradeKey))
            {
                TradeKey = TradeKey.Mask();
            }
            if (!string.IsNullOrWhiteSpace(NoticeKey))
            {
                NoticeKey = NoticeKey.Mask();
            }
            return JsonConvert.SerializeObject(this);
        }
    }
}
