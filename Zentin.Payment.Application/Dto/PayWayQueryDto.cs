

using Zentin.Payment.Application.Contracts.Queries.Abstractions;

namespace Zentin.Payment.Application.Dto
{
    /// <summary>
    /// Pay way query
    /// </summary>
    public class PayWayQueryDto : PagedQuery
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
    }
}
