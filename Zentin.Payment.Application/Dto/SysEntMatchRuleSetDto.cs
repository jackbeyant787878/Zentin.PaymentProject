namespace Zentin.Payment.Application.Dto
{
    public class SysEntMatchRuleSetDto
    {
        /// <summary>
        /// Owning system: MGR-operating platform, AGENT-agent center, MCH-merchant center
        /// </summary>
        public string SysType { get; set; }

        /// <summary>
        /// Operation type: add-create, delete-delete, modify-update
        /// </summary>
        public string OpType { get; set; }

        /// <summary>
        /// Entitlement ID collection
        /// </summary>
        public List<string> EntIds { get; set; }

        /// <summary>
        /// Entitlement match rule
        /// </summary>
        public SysEntitlementDto.EntMatchRule MatchRule { get; set; }
    }
}
