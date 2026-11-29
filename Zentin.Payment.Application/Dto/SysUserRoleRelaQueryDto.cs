

using Zentin.Payment.Application.Contracts.Queries.Abstractions;

namespace Zentin.Payment.Application.Dto
{
    /// <summary>
    /// Operator <-> role relation query
    /// </summary>
    public class SysUserRoleRelaQueryDto : PagedQuery
    {
        /// <summary>
        /// User ID
        /// </summary>
        public long? UserId { get; set; }
    }
}
