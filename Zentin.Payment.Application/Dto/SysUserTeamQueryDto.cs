

using Zentin.Payment.Application.Contracts.Queries.Abstractions;

namespace Zentin.Payment.Application.Dto
{
    /// <summary>
    /// User team query
    /// </summary>
    public class SysUserTeamQueryDto : PagedQuery
    {
        /// <summary>
        /// Team ID
        /// </summary>
        public long? TeamId { get; set; }

        /// <summary>
        /// Team name
        /// </summary>
        public string TeamName { get; set; }

        /// <summary>
        /// Team number
        /// </summary>
        public string TeamNo { get; set; }

        /// <summary>
        /// Owning merchant ID / agent ID / 0 (platform)
        /// </summary>
        public string BelongInfoId { get; set; }

        /// <summary>
        /// Owning system: MGR-operating platform, AGENT-agent center, MCH-merchant center
        /// </summary>
        public string SysType { get; set; }
    }
}
