namespace Zentin.Payment.Application.Dto
{
    /// <summary>
    /// Usable pay way query
    /// </summary>
    public class PayWayUsableQueryDto : PayWayQueryDto
    {
        /// <summary>
        /// Config mode: 
        /// mgrIsv-ISV
        /// mgrAgent-agent
        /// mgrMch-merchant
        /// mgrApplyment-applyment
        /// agentSelf-agent itself
        /// agentSubagent-sub-agent
        /// agentMch-agent merchant
        /// agentApplyment-agent applyment
        /// mchSelfApp1-merchant own app (normal merchant)
        /// mchSelfApp2--merchant own app (special merchant)
        /// mchApplyment--merchant applyment
        /// </summary>
        public string ConfigMode { get; set; }

        /// <summary>
        /// ISV number / merchant number / app ID
        /// </summary>
        public string InfoId { get; set; }

        /// <summary>
        /// Pay interface
        /// </summary>
        public string IfCode { get; set; }
    }
}
