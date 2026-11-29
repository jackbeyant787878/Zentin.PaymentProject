using static Zentin.Payment.Application.Dto.PayRateConfigSaveDto;

namespace Zentin.Payment.Application.Dto
{
    public class AvailablePayInterfaceDto
    {
        /// <summary>
        /// Interface code, all lowercase, e.g. wxpay alipay 
        /// </summary>
        public string IfCode { get; set; }

        /// <summary>
        /// Interface name
        /// </summary>
        public string IfName { get; set; }

        /// <summary>
        /// Payment parameter config page type: 1-JSON rendering, 2-custom
        /// </summary>
        public sbyte ConfigPageType { get; set; }

        /// <summary>
        /// UI display: card icon
        /// </summary>
        public string Icon { get; set; }

        /// <summary>
        /// UI display: card background color
        /// </summary>
        public string BgColor { get; set; }

        /// <summary>
        /// Interface config parameters, JSON string
        /// </summary>
        public string IfParams { get; set; }

        /// <summary>
        /// Pay interface fee rate
        /// </summary>
        public decimal? IfRate { get; set; }

        /// <summary>
        /// Passage ID
        /// </summary>
        public long? PassageId { get; set; }

        /// <summary>
        /// Passage fee rate
        /// </summary>
        public decimal? Rate { get; set; }

        /// <summary>
        /// Passage state: 0-disabled, 1-enabled
        /// </summary>
        public sbyte? State { get; set; }

        /// <summary>
        /// Pay way fee rate
        /// </summary>
        public PayRateConfigItem PayWayFee { get; set; }
    }
}
