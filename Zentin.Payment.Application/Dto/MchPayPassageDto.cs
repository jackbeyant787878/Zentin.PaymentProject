namespace Zentin.Payment.Application.Dto
{
    /// <summary>
    /// Merchant pay passage
    /// </summary>
    public class MchPayPassageDto
    {
        /// <summary>
        /// ID
        /// </summary>
        public long? Id { get; set; }

        /// <summary>
        /// Merchant number
        /// </summary>
        public string MchNo { get; set; }

        /// <summary>
        /// App ID
        /// </summary>
        public string AppId { get; set; }

        /// <summary>
        /// Pay interface
        /// </summary>
        public string IfCode { get; set; }

        /// <summary>
        /// Pay way
        /// </summary>
        public string WayCode { get; set; }

        /// <summary>
        /// Pay way fee rate
        /// </summary>
        public decimal Rate { get; set; }

        /// <summary>
        /// Pay way fee rate description
        /// </summary>
        public string RateDesc { get; set; }

        /// <summary>
        /// Risk control data
        /// </summary>
        public string RiskConfig { get; set; }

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
    }
}
