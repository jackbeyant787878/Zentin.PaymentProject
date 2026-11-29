using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace Zentin.Payment.Application.Dto
{
    /// <summary>
    /// System role create DTO
    /// </summary>
    public class SysRoleCreateDto
    {
        /// <summary>
        /// Role ID, prefixed with ROLE_
        /// </summary>
        [BindNever]
        public string RoleId { get; set; }

        /// <summary>
        /// Role name
        /// </summary>
        public string RoleName { get; set; }

        /// <summary>
        /// Owning system: MGR-operating platform, AGENT-agent center, MCH-merchant center
        /// </summary>
        [BindNever]
        public string SysType { get; set; }

        /// <summary>
        /// Owning merchant ID / agent ID / 0 (platform)
        /// </summary>
        [BindNever]
        public string BelongInfoId { get; set; }

        /// <summary>
        /// Updated time
        /// </summary>
        [BindNever]
        public DateTime? UpdatedAt { get; set; } = DateTime.Now;

        /// <summary>
        /// Entitlement ID collection
        /// </summary>
        public List<string> EntIds { get; set; }
    }
}
