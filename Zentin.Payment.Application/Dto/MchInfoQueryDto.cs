
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Zentin.Payment.Application.Contracts.Queries.Abstractions;

namespace Zentin.Payment.Application.Dto
{
    /// <summary>
    /// Merchant info query
    /// </summary>
    public class MchInfoQueryDto : PagedQuery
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
        /// Type: 1-normal merchant, 2-special merchant (ISV mode)
        /// </summary>
        public byte? Type { get; set; }

        /// <summary>
        /// Merchant level: M0-simple mode (simplified UI, basic collection only), M1-advanced mode (supports API calls, app config, division and transfer features)
        /// </summary>
        public string MchLevel { get; set; }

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
        [BindNever]
        public string ContactName { get; set; }

        /// <summary>
        /// Contact mobile number
        /// </summary>
        [BindNever]
        public string ContactTel { get; set; }

        /// <summary>
        /// Contact email
        /// </summary>
        [BindNever]
        public string ContactEmail { get; set; }

        /// <summary>
        /// Merchant state: 0-disabled, 1-normal
        /// </summary>
        public byte? State { get; set; }

        /// <summary>
        /// Creator user ID
        /// </summary>
        public long? CreatedUid { get; set; }
    }
}
