
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Zentin.Payment.Application.Contracts.Queries.Abstractions;

namespace Zentin.Payment.Application.Dto
{
    /// <summary>
    /// Pay order query
    /// </summary>
    public class PayOrderQueryDto : DatePagedQuery
    {
        /// <summary>
        /// Pay order ID
        /// </summary>
        public string PayOrderId { get; set; }

        /// <summary>
        /// Union order ID (three-in-one order)
        /// </summary>
        public string UnionOrderId { get; set; }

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
        /// Store ID
        /// </summary>
        public long? StoreId { get; set; }

        /// <summary>
        /// Store name
        /// </summary>
        public string StoreName { get; set; }

        /// <summary>
        /// Merchant name
        /// </summary>
        [BindNever]
        public string MchName { get; set; }

        /// <summary>
        /// Type: 1-normal merchant, 2-special merchant (ISV mode)
        /// </summary>
        [BindNever]
        public byte? MchType { get; set; }

        /// <summary>
        /// Merchant order number
        /// </summary>
        public string MchOrderNo { get; set; }

        /// <summary>
        /// Pay interface code
        /// </summary>
        public string IfCode { get; set; }

        /// <summary>
        /// Pay way code
        /// </summary>
        public string WayCode { get; set; }

        /// <summary>
        /// Payment amount, in cents
        /// </summary>
        [BindNever]
        public long Amount { get; set; }

        /// <summary>
        /// Merchant fee rate snapshot
        /// </summary>
        [BindNever]
        public decimal MchFeeRate { get; set; }

        /// <summary>
        /// Merchant fee, in cents
        /// </summary>
        [BindNever]
        public long MchFeeAmount { get; set; }

        /// <summary>
        /// Three-letter currency code, RMB: CNY
        /// </summary>
        [BindNever]
        public string Currency { get; set; }

        /// <summary>
        /// Pay state: 0-created, 1-paying, 2-success, 3-failed, 4-revoked, 5-refunded, 6-closed
        /// </summary>
        public byte? State { get; set; }

        /// <summary>
        /// Downstream callback state: 0-not sent, 1-sent
        /// </summary>
        public byte NotifyState { get; set; }

        /// <summary>
        /// Client IP
        /// </summary>
        [BindNever]
        public string ClientIp { get; set; }

        /// <summary>
        /// Product title
        /// </summary>
        [BindNever]
        public string Subject { get; set; }

        /// <summary>
        /// Product description
        /// </summary>
        [BindNever]
        public string Body { get; set; }

        /// <summary>
        /// Channel-specific extra parameters
        /// </summary>
        [BindNever]
        public string ChannelExtra { get; set; }

        /// <summary>
        /// Channel user identifier, e.g. WeChat openId, Alipay account
        /// </summary>
        [BindNever]
        public string ChannelUser { get; set; }

        /// <summary>
        /// Channel order number
        /// </summary>
        public string ChannelOrderNo { get; set; }

        /// <summary>
        /// User payment voucher transaction number (WeChat/Alipay transaction ID)
        /// </summary>
        public string PlatformOrderNo { get; set; }

        /// <summary>
        /// User payment voucher merchant order number
        /// </summary>
        public string PlatformMchOrderNo { get; set; }

        /// <summary>
        /// Refund state: 0-no actual refund, 1-partial refund, 2-full refund
        /// </summary>
        [BindNever]
        public byte RefundState { get; set; }

        /// <summary>
        /// Refund count
        /// </summary>
        [BindNever]
        public int RefundTimes { get; set; }

        /// <summary>
        /// Total refund amount, in cents
        /// </summary>
        [BindNever]
        public long RefundAmount { get; set; }

        /// <summary>
        /// Order division mode: 0-division not allowed for this order, 1-auto division per config after payment success, 2-manual division by merchant (unfreeze merchant amount)
        /// </summary>
        [BindNever]
        public byte? DivisionMode { get; set; }

        /// <summary>
        /// 0-no division yet, 1-waiting for division task, 2-division processing, 3-division task finished (state not reflected)
        /// </summary>
        public byte? DivisionState { get; set; }

        /// <summary>
        /// Latest division time
        /// </summary>
        [BindNever]
        public DateTime? DivisionLastTime { get; set; }

        /// <summary>
        /// Channel payment error code
        /// </summary>
        [BindNever]
        public string ErrCode { get; set; }

        /// <summary>
        /// Channel payment error message
        /// </summary>
        [BindNever]
        public string ErrMsg { get; set; }

        /// <summary>
        /// Merchant extension parameter
        /// </summary>
        [BindNever]
        public string ExtParam { get; set; }

        /// <summary>
        /// Async notify URL
        /// </summary>
        [BindNever]
        public string NotifyUrl { get; set; }

        /// <summary>
        /// Page return URL
        /// </summary>
        [BindNever]
        public string ReturnUrl { get; set; }

        /// <summary>
        /// Order expiration time
        /// </summary>
        [BindNever]
        public DateTime? ExpiredTime { get; set; }

        /// <summary>
        /// Order payment success time
        /// </summary>
        [BindNever]
        public DateTime? SuccessTime { get; set; }

        /// <summary>
        /// Created time
        /// </summary>
        [BindNever]
        public DateTime? CreatedAt { get; set; }

        /// <summary>
        /// Updated time
        /// </summary>
        [BindNever]
        public DateTime? UpdatedAt { get; set; }
    }
}
