namespace Zentin.Payment.Application.Dto
{
    /// <summary>
    /// Transfer order
    /// </summary>
    public class TransferOrderDto
    {
        /// <summary>
        /// Transfer order ID
        /// </summary>
        public string TransferId { get; set; }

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
        /// Entry type: WX_CASH-WeChat change; ALIPAY_CASH-Alipay transfer; BANK_CARD-bank card
        /// </summary>
        public string EntryType { get; set; }

        /// <summary>
        /// Transfer amount, in cents
        /// </summary>
        public long Amount { get; set; }

        /// <summary>
        /// Three-letter currency code, RMB: CNY
        /// </summary>
        public string Currency { get; set; }

        /// <summary>
        /// Payee account number
        /// </summary>
        public string AccountNo { get; set; }

        /// <summary>
        /// Payee name
        /// </summary>
        public string AccountName { get; set; }

        /// <summary>
        /// Payee bank name
        /// </summary>
        public string BankName { get; set; }

        /// <summary>
        /// Transfer remark
        /// </summary>
        public string TransferDesc { get; set; }

        /// <summary>
        /// Client IP
        /// </summary>
        public string ClientIp { get; set; }

        /// <summary>
        /// Transfer state: 0-created, 1-transferring, 2-success, 3-failed, 4-closed
        /// </summary>
        public byte State { get; set; }

        /// <summary>
        /// Channel-specific extra parameters
        /// </summary>
        public string ChannelExtra { get; set; }

        /// <summary>
        /// Channel order number
        /// </summary>
        public string ChannelOrderNo { get; set; }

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
        /// Transfer success time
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
