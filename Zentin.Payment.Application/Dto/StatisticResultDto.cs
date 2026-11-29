namespace Zentin.Payment.Application.Dto
{
    /// <summary>
    /// Statistic result
    /// </summary>
    public class StatisticResultDto
    {
        public string GroupDate { get; set; }

        /// <summary>
        /// Merchant number
        /// </summary>
        public string MchNo { get; set; }

        /// <summary>
        /// Merchant name
        /// </summary>
        public string MchName { get; set; }

        /// <summary>
        /// Agent number
        /// </summary>
        public string AgentNo { get; set; }

        /// <summary>
        /// Agent name
        /// </summary>
        public string AgentName { get; set; }

        /// <summary>
        /// ISV number
        /// </summary>
        public string IsvNo { get; set; }

        /// <summary>
        /// ISV name
        /// </summary>
        public string IsvName { get; set; }

        /// <summary>
        /// Channel code
        /// </summary>
        public string IfCode { get; set; }

        /// <summary>
        /// Channel name
        /// </summary>
        public string IfName { get; set; }

        /// <summary>
        /// Store ID
        /// </summary>
        public long? StoreId { get; set; }

        /// <summary>
        /// Store name
        /// </summary>
        public string StoreName { get; set; }

        /// <summary>
        /// Pay way code
        /// </summary>
        public string WayCode { get; set; }

        /// <summary>
        /// Pay way name
        /// </summary>
        public string WayName { get; set; }

        /// <summary>
        /// Pay type: WECHAT-WeChat, ALIPAY-Alipay, YSFPAY-UnionPay QuickPass, UNIONPAY-UnionPay, DCEPPAY-digital RMB, OTHER-other
        /// </summary>
        public string WayType { get; set; }

        /// <summary>
        /// Pay type name
        /// </summary>
        public string WayTypeName { get; set; }

        public long AllAmount { get; set; }
        public long AllCount { get; set; }
        public long PayAmount { get; set; }
        public long PayCount { get; set; }
        public decimal Round { get; set; }
        public long Fee { get; set; }
        public long RefundAmount { get; set; }
        public long RefundCount { get; set; }
        public long RefundFee { get; set; }
    }
}
