namespace Zentin.Payment.Application.Dto
{
    /// <summary>
    /// Pay fee rate tier config
    /// </summary>
    public class PayRateLevelConfigDto
    {
        /// <summary>
        /// ID
        /// </summary>
        public long Id { get; set; }

        /// <summary>
        /// Pay fee rate config ID
        /// </summary>
        public long RateConfigId { get; set; }

        /// <summary>
        /// Bank card type: DEBIT-debit card, CREDIT-credit card
        /// </summary>
        public string BankCardType { get; set; }

        /// <summary>
        /// Minimum amount: calculation applies when greater than this value
        /// </summary>
        public int MinAmount { get; set; }

        /// <summary>
        /// Maximum amount: calculation applies when less than or equal to this value
        /// </summary>
        public int MaxAmount { get; set; }

        /// <summary>
        /// Minimum fee
        /// </summary>
        public int MinFee { get; set; }

        /// <summary>
        /// Maximum (capped) fee
        /// </summary>
        public int MaxFee { get; set; }

        /// <summary>
        /// Pay way fee rate
        /// </summary>
        public decimal? FeeRate { get; set; }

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
