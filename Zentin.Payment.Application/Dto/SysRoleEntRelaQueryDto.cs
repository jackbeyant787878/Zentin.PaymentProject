

using Zentin.Payment.Application.Contracts.Queries.Abstractions;

namespace Zentin.Payment.Application.Dto
{
    /// <summary>
    /// System role entitlement relate query
    /// </summary>
    public class SysRoleEntRelaQueryDto : PagedQuery
    {
        /// <summary>
        /// Role ID
        /// </summary>
        public string RoleId { get; set; }
    }
}
