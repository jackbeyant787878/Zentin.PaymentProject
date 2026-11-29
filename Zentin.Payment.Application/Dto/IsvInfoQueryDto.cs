
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Zentin.Payment.Application.Contracts.Queries.Abstractions;

namespace Zentin.Payment.Application.Dto
{
    /// <summary>
    /// ISV info query
    /// </summary>
    public class IsvInfoQueryDto : PagedQuery
    {
        /// <summary>
        /// ISV number
        /// </summary>
        public string IsvNo { get; set; }

        /// <summary>
        /// ISV name
        /// </summary>
        public string IsvName { get; set; }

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
        /// State: 0-disabled, 1-normal
        /// </summary>
        public byte? State { get; set; }

        /// <summary>
        /// Remark
        /// </summary>
        [BindNever]
        public string Remark { get; set; }
    }
}
