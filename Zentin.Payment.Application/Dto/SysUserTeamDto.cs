namespace Zentin.Payment.Application.Dto
{
    /// <summary>
    /// User team info
    /// </summary>
    public class SysUserTeamDto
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
        /// Statistic period: year-year, quarter-quarter, month-month, week-week
        /// </summary>
        public string StatRangeType { get; set; }

        /// <summary>
        /// Owning system: MGR-operating platform, AGENT-agent platform, MCH-merchant center
        /// </summary>
        public string SysType { get; set; }

        /// <summary>
        /// Owning merchant ID / agent ID / 0 (platform)
        /// </summary>
        public string BelongInfoId { get; set; }

        /// <summary>
        /// Creator user ID
        /// </summary>
        public long? CreatedUid { get; set; }

        /// <summary>
        /// Creator name
        /// </summary>
        public string CreatedBy { get; set; }

        /// <summary>
        /// Created time
        /// </summary>
        public DateTime? CreatedAt { get; set; }

        /// <summary>
        /// Updated time
        /// </summary>
        public DateTime? UpdatedAt { get; set; }
    }
}
