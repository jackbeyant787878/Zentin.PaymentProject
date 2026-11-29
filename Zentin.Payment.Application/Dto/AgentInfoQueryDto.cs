
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Zentin.Payment.Application.Contracts.Queries.Abstractions;

namespace Zentin.Payment.Application.Dto
{
    /// <summary>
    /// Agent info query
    /// </summary>
    public class AgentInfoQueryDto : PagedQuery
    {
        /// <summary>
        /// Agent number
        /// </summary>
        public string AgentNo { get; set; }

        /// <summary>
        /// Agent name
        /// </summary>
        public string AgentName { get; set; }

        /// <summary>
        /// Initial user ID (the user allowed to log in as the agent when the agent is created)
        /// </summary>
        public string LoginUsername { get; set; }

        /// <summary>
        /// Agent type: 1-individual, 2-enterprise
        /// </summary>
        [BindNever]
        public byte AgentType { get; set; }

        /// <summary>
        /// Parent agent number
        /// </summary>
        public string Pid { get; set; }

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
        /// Agent state: 0-disabled, 1-normal
        /// </summary>
        public byte? State { get; set; }
    }
}
