namespace Zentin.Payment.Application.Dto
{
    /// <summary>
    /// Merchant notify record
    /// </summary>
    public class MchNotifyRecordDto
    {
        /// <summary>
        /// Merchant notify record ID
        /// </summary>
        public long NotifyId { get; set; }

        /// <summary>
        /// Order ID
        /// </summary>
        public string OrderId { get; set; }

        /// <summary>
        /// Order type: 1-payment, 2-refund
        /// </summary>
        public byte OrderType { get; set; }

        /// <summary>
        /// Merchant order number
        /// </summary>
        public string MchOrderNo { get; set; }

        /// <summary>
        /// Merchant number
        /// </summary>
        public string MchNo { get; set; }

        /// <summary>
        /// Agent number
        /// </summary>
        public string AgentNo { get; set; }

        /// <summary>
        /// ISV number
        /// </summary>
        public string IsvNo { get; set; }

        /// <summary>
        /// App ID
        /// </summary>
        public string AppId { get; set; }

        /// <summary>
        /// Notify URL
        /// </summary>
        public string NotifyUrl { get; set; }

        /// <summary>
        /// Notify request method
        /// </summary>
        public string ReqMethod { get; set; }

        /// <summary>
        /// Notify request media type
        /// </summary>
        public string ReqMediaType { get; set; }

        /// <summary>
        /// Notify request body
        /// </summary>
        public string ReqBody { get; set; }

        /// <summary>
        /// Notify response result
        /// </summary>
        public string ResResult { get; set; }

        /// <summary>
        /// Notify count
        /// </summary>
        public int NotifyCount { get; set; }

        /// <summary>
        /// Max notify count, default 6
        /// </summary>
        public int NotifyCountLimit { get; set; }

        /// <summary>
        /// Notify state: 1-notifying, 2-success, 3-failed
        /// </summary>
        public byte State { get; set; }

        /// <summary>
        /// Last notify time
        /// </summary>
        public DateTime LastNotifyTime { get; set; }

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
