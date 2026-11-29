

using Zentin.Payment.Application.Contracts;

namespace Zentin.Payment.Application.Dto
{
    /// <summary>
    /// Pay order
    /// </summary>
    public class PayOrderDto : ExtensibleDto
    {
        /// <summary>
        /// Pay order ID
        /// </summary>
        public string PayOrderId { get; set; }

        /// <summary>
        /// Merchant number
        /// </summary>
        public string MchNo { get; set; }

        /// <summary>
        /// Merchant name
        /// </summary>
        public string MchName { get; set; }

        /// <summary>
        /// Merchant short name
        /// </summary>
        public string MchShortName { get; set; }

        /// <summary>
        /// Agent number
        /// </summary>
        public string AgentNo { get; set; }

        /// <summary>
        /// Agent name
        /// </summary>
        public string AgentName { get; set; }

        /// <summary>
        /// Agent short name
        /// </summary>
        public string AgentShortName { get; set; }

        /// <summary>
        /// ISV number
        /// </summary>
        public string IsvNo { get; set; }

        /// <summary>
        /// ISV name
        /// </summary>
        public string IsvName { get; set; }

        /// <summary>
        /// ISV short name
        /// </summary>
        public string IsvShortName { get; set; }

        /// <summary>
        /// App ID
        /// </summary>
        public string AppId { get; set; }

        /// <summary>
        /// App name
        /// </summary>
        public string AppName { get; set; }

        /// <summary>
        /// Store ID
        /// </summary>
        public long? StoreId { get; set; }

        /// <summary>
        /// Store name
        /// </summary>
        public string StoreName { get; set; }

        /// <summary>
        /// QR code ID
        /// </summary>
        public string QrcId { get; set; }

        /// <summary>
        /// Type: 1-normal merchant, 2-special merchant (ISV mode)
        /// </summary>
        public byte MchType { get; set; }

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
        /// Pay type: WECHAT-WeChat, ALIPAY-Alipay, YSFPAY-UnionPay QuickPass, UNIONPAY-UnionPay, DCEPPAY-digital RMB, OTHER-other
        /// </summary>
        public string WayType { get; set; }

        /// <summary>
        /// Payment amount, in cents
        /// </summary>
        public long Amount { get; set; }

        /// <summary>
        /// Merchant fee rate snapshot
        /// </summary>
        public decimal MchFeeRate { get; set; }

        /// <summary>
        /// Merchant fee rate snapshot description
        /// </summary>
        public string MchFeeRateDesc { get; set; }

        /// <summary>
        /// Merchant fee (actual fee), in cents
        /// </summary>
        public long MchFeeAmount { get; set; }

        /// <summary>
        /// Acquiring fee, in cents
        /// </summary>
        public long MchOrderFeeAmount { get; set; }

        /// <summary>
        /// Three-letter currency code, RMB: CNY
        /// </summary>
        public string Currency { get; set; }

        /// <summary>
        /// Pay state: 0-created, 1-paying, 2-success, 3-failed, 4-revoked, 5-refunded, 6-closed
        /// </summary>
        public byte State { get; set; }

        /// <summary>
        /// Downstream callback state: 0-not sent, 1-sent
        /// </summary>
        public byte NotifyState { get; set; }

        /// <summary>
        /// Client IP
        /// </summary>
        public string ClientIp { get; set; }

        /// <summary>
        /// Product title
        /// </summary>
        public string Subject { get; set; }

        /// <summary>
        /// Product description
        /// </summary>
        public string Body { get; set; }

        /// <summary>
        /// Seller remark
        /// </summary>
        public string SellerRemark { get; set; }

        /// <summary>
        /// Buyer remark
        /// </summary>
        public string BuyerRemark { get; set; }

        /// <summary>
        /// Channel merchant number
        /// </summary>
        public string ChannelMchNo { get; set; }

        /// <summary>
        /// Channel ISV institution number
        /// </summary>
        public string ChannelIsvNo { get; set; }

        /// <summary>
        /// Channel-specific extra parameters
        /// </summary>
        public string ChannelExtra { get; set; }

        /// <summary>
        /// Channel user identifier, e.g. WeChat openId, Alipay account
        /// </summary>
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
        public byte RefundState { get; set; }

        /// <summary>
        /// Refund count
        /// </summary>
        public int RefundTimes { get; set; }

        /// <summary>
        /// Total refund amount, in cents
        /// </summary>
        public long RefundAmount { get; set; }

        /// <summary>
        /// Order division mode: 0-division not allowed for this order, 1-auto division per config after payment success, 2-manual division by merchant (unfreeze merchant amount)
        /// </summary>
        public byte? DivisionMode { get; set; }

        /// <summary>
        /// 0-no division yet, 1-waiting for division task, 2-division processing, 3-division task finished (state not reflected)
        /// </summary>
        public byte? DivisionState { get; set; }

        /// <summary>
        /// Latest division time
        /// </summary>
        public DateTime? DivisionLastTime { get; set; }

        /// <summary>
        /// Channel payment error code
        /// </summary>
        public string ErrCode { get; set; }

        /// <summary>
        /// Channel payment error message
        /// </summary>
        public string ErrMsg { get; set; }

        /// <summary>
        /// Merchant extension parameter
        /// </summary>
        public string ExtParam { get; set; }

        /// <summary>
        /// Async notify URL
        /// </summary>
        public string NotifyUrl { get; set; }

        /// <summary>
        /// Page return URL
        /// </summary>
        public string ReturnUrl { get; set; }

        /// <summary>
        /// Order expiration time
        /// </summary>
        public DateTime? ExpiredTime { get; set; }

        /// <summary>
        /// Order payment success time
        /// </summary>
        public DateTime? SuccessTime { get; set; }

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
