

using Zentin.Payment.Application.Contracts.Queries.Abstractions;

namespace Zentin.Payment.Application.Dto
{
    public class SysUserQueryDto : PagedQuery
    {
        /// <summary>
        /// System user ID
        /// </summary>
        public long? SysUserId { get; set; }

        /// <summary>
        /// Real name
        /// </summary>
        public string Realname { get; set; }

        /// <summary>
        /// User type: 1-super admin, 2-normal operator, 3-merchant extender, 11-store manager, 12-store clerk
        /// </summary>
        public byte? UserType { get; set; }

        /// <summary>
        /// Owning system: MGR-operating platform, AGENT-agent center, MCH-merchant center
        /// </summary>
        public string SysType { get; set; }

        /// <summary>
        /// Owning merchant ID / agent ID / 0 (platform)
        /// </summary>
        public string BelongInfoId { get; set; }
    }
}
