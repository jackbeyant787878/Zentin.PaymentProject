namespace Zentin.Payment.Application.Dto
{
    /// <summary>
    /// Pay way
    /// </summary>
    public class PayWayDto
    {
        /// <summary>
        /// Pay way code, e.g. wxpay_jsapi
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
        /// Created time
        /// </summary>
        public DateTime? CreatedAt { get; set; }

        /// <summary>
        /// Updated time
        /// </summary>
        public DateTime? UpdatedAt { get; set; }

        /// <summary>
        /// State: true-enabled, false-disabled
        /// </summary>
        public bool State { get; set; }
    }
}
