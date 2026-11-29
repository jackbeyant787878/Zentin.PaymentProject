
using Newtonsoft.Json.Linq;
using Zentin.Payment.Application.Contracts;

namespace Zentin.Payment.Application.Dto
{
    /// <summary>
    /// Merchant info
    /// </summary>
    public class MchInfoDto : ExtensibleDto
    {
        /// <summary>
        /// Merchant number
        /// </summary>
        public string MchNo { get; set; }

        /// <summary>
        /// Merchant name
        /// </summary>
        public string MchName { get; set; }

        /// <summary>
        /// Merchant short name
        /// </summary>
        public string MchShortName { get; set; }

        /// <summary>
        /// Type: 1-normal merchant, 2-special merchant (ISV mode)
        /// </summary>
        public byte Type { get; set; }

        /// <summary>
        /// Merchant level: M0-simple mode (simplified UI, basic collection only), M1-advanced mode (supports API calls, app config, division and transfer features)
        /// </summary>
        public string MchLevel { get; set; }

        /// <summary>
        /// Refund modes ["plat", "api"]: platform refund, API refund; platform refund must include API refund.
        /// </summary>
        public JArray RefundMode { get; set; }

        /// <summary>
        /// Payment password
        /// </summary>
        public string Sipw { get; set; }

        /// <summary>
        /// Top-level agent number
        /// </summary>
        public string TopAgentNo { get; set; }

        /// <summary>
        /// Agent number
        /// </summary>
        public string AgentNo { get; set; }

        /// <summary>
        /// ISV number
        /// </summary>
        public string IsvNo { get; set; }

        /// <summary>
        /// Contact name
        /// </summary>
        public string ContactName { get; set; }

        /// <summary>
        /// Contact mobile number
        /// </summary>
        public string ContactTel { get; set; }

        /// <summary>
        /// Contact email
        /// </summary>
        public string ContactEmail { get; set; }

        /// <summary>
        /// Merchant state: 0-disabled, 1-normal
        /// </summary>
        public byte State { get; set; }

        /// <summary>
        /// Merchant remark
        /// </summary>
        public string Remark { get; set; }

        /// <summary>
        /// Initial user ID (the user allowed to log in as the merchant when the merchant is created)
        /// </summary>
        public long? InitUserId { get; set; }

        /// <summary>
        /// Creator user ID
        /// </summary>
        public long? CreatedUid { get; set; }

        /// <summary>
        /// Creator name
        /// </summary>
        public string CreatedBy { get; set; }

        /// <summary>
        /// Created time
        /// </summary>
        public DateTime? CreatedAt { get; set; }

        /// <summary>
        /// Updated time
        /// </summary>
        public DateTime? UpdatedAt { get; set; }
    }
}
