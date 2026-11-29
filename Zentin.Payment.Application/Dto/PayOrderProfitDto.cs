namespace Zentin.Payment.Application.Dto
{
    public class PayOrderProfitDto
    {
        /// <summary>
        /// ID
        /// </summary>
        public long Id { get; set; }

        /// <summary>
        /// PLATFORM_PROFIT - platform profit account, PLATFORM_INACCOUNT - platform incoming account, or agent ID
        /// </summary>
        public string InfoId { get; set; }

        /// <summary>
        /// Platform or agent name
        /// </summary>
        public string InfoName { get; set; }

        /// <summary>
        /// PLATFORM - operating platform, AGENT - agent
        /// </summary>
        public string InfoType { get; set; }

        /// <summary>
        /// Pay order ID (corresponds to t_pay_order)
        /// </summary>
        public string PayOrderId { get; set; }

        /// <summary>
        /// Fee rate snapshot
        /// </summary>
        public decimal FeeRate { get; set; }

        /// <summary>
        /// Fee rate snapshot description
        /// </summary>
        public string FeeRateDesc { get; set; }

        /// <summary>
        /// Fee (actual fee), in cents
        /// </summary>
        public long FeeAmount { get; set; }

        /// <summary>
        /// Acquiring fee, in cents
        /// </summary>
        public long OrderFeeAmount { get; set; }

        /// <summary>
        /// Profit sharing rate (profit margin)
        /// </summary>
        public decimal ProfitRate { get; set; }

        /// <summary>
        /// Profit sharing amount (actual profit), in cents
        /// </summary>
        public long ProfitAmount { get; set; }

        /// <summary>
        /// Acquiring profit sharing amount, in cents
        /// </summary>
        public long OrderProfitAmount { get; set; }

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
