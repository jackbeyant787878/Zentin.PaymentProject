
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Zentin.Payment.Application.Contracts.Queries.Abstractions;

namespace Zentin.Payment.Application.Dto
{
    /// <summary>
    /// Merchant app query
    /// </summary>
    public class MchAppQueryDto : PagedQuery
    {
        /// <summary>
        /// App ID
        /// </summary>
        public string AppId { get; set; }

        /// <summary>
        /// App name
        /// </summary>
        public string AppName { get; set; }

        /// <summary>
        /// Merchant number
        /// </summary>
        public string MchNo { get; set; }

        /// <summary>
        /// App state: 0-disabled, 1-normal
        /// </summary>
        public byte? State { get; set; }

        /// <summary>
        /// Remark
        /// </summary>
        [BindNever]
        public string Remark { get; set; }
    }
}
