using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace Zentin.Payment.Application.Dto
{
    /// <summary>
    /// System role modify DTO
    /// </summary>
    public class SysRoleModifyDto
    {
        /// <summary>
        /// Role ID, prefixed with ROLE_
        /// </summary>
        public string RoleId { get; set; }

        /// <summary>
        /// Role name
        /// </summary>
        public string RoleName { get; set; }

        /// <summary>
        /// Owning system: MGR-operating platform, AGENT-agent center, MCH-merchant center
        /// </summary>
        public string SysType { get; set; }

        /// <summary>
        /// Owning merchant ID / agent ID / 0 (platform)
        /// </summary>
        public string BelongInfoId { get; set; }

        /// <summary>
        /// Updated time
        /// </summary>
        [BindNever]
        public DateTime? UpdatedAt { get; set; }

        public List<string> EntIds { get; set; }
    }
}
