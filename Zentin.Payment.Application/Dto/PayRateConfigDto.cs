namespace Zentin.Payment.Application.Dto
{
    /// <summary>
    /// Pay fee rate config
    /// </summary>
    public class PayRateConfigDto
    {
        /// <summary>
        /// ID
        /// </summary>
        public long Id { get; set; }

        /// <summary>
        /// Config type: ISVCOST-ISV base cost, AGENTRATE-agent rate, AGENTDEF-agent default rate, MCHAPPLYDEF-merchant applyment default rate, MCHRATE-merchant rate
        /// </summary>
        public string ConfigType { get; set; }

        /// <summary>
        /// Account type: ISV-ISV, ISV_OAUTH2-ISV oauth2, AGENT-agent, MCH_APP-merchant app, MCH_APP_OAUTH2-merchant app oauth2
        /// </summary>
        public string InfoType { get; set; }

        /// <summary>
        /// ISV number / agent number / merchant number / app ID
        /// </summary>
        public string InfoId { get; set; }

        /// <summary>
        /// Pay interface
        /// </summary>
        public string IfCode { get; set; }

        /// <summary>
        /// Pay way
        /// </summary>
        public string WayCode { get; set; }

        /// <summary>
        /// Fee type: SINGLE-per-transaction rate, LEVEL-tiered rate
        /// </summary>
        public string FeeType { get; set; }

        /// <summary>
        /// Tier mode: NORMAL-normal mode, UNIONPAY-UnionPay mode
        /// </summary>
        public string LevelMode { get; set; }

        /// <summary>
        /// Pay way fee rate
        /// </summary>
        public decimal? FeeRate { get; set; }

        /// <summary>
        /// Whether applyment is supported: 0-no, 1-yes
        /// </summary>
        public byte ApplymentSupport { get; set; }

        /// <summary>
        /// State: 0-disabled, 1-enabled
        /// </summary>
        public byte State { get; set; }

        /// <summary>
        /// Created time
        /// </summary>
        public DateTime? CreatedAt { get; set; }

        /// <summary>
        /// Updated time
        /// </summary>
        public DateTime? UpdatedAt { get; set; }

        public List<PayRateLevelConfigDto> PayRateLevelConfigs { get; set; }
    }
}
