namespace Zentin.Payment.Application.Dto
{
    /// <summary>
    /// Pay fee rate config with info
    /// </summary>
    public class PayRateConfigInfoDto : PayRateConfigDto
    {
        /// <summary>
        /// Name
        /// </summary>
        public string InfoName { get; set; }

        /// <summary>
        /// Agent level: 1-first level, 2-second level, 3-third level ...
        /// </summary>
        public byte? AgentLevel { get; set; }

        /// <summary>
        /// Pay way fee rate description
        /// </summary>
        public string FeeRateDesc { get; set; }
    }
}
