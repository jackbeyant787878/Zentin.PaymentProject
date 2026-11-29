
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Zentin.Payment.Application.Contracts.Queries.Abstractions;

namespace Zentin.Payment.Application.Dto
{
    /// <summary>
    /// Transfer order query
    /// </summary>
    public class TransferOrderQueryDto : DatePagedQuery
    {
        /// <summary>
        /// Transfer order ID
        /// </summary>
        public string TransferId { get; set; }

        /// <summary>
        /// Union order ID (three-in-one order)
        /// </summary>
        public string UnionOrderId { get; set; }

        /// <summary>
        /// Merchant number
        /// </summary>
        public string MchNo { get; set; }

        /// <summary>
        /// ISV number
        /// </summary>
        public string IsvNo { get; set; }

        /// <summary>
        /// App ID
        /// </summary>
        public string AppId { get; set; }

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
        [BindNever]
        public string IfCode { get; set; }

        /// <summary>
        /// Entry type: WX_CASH-WeChat change; ALIPAY_CASH-Alipay transfer; BANK_CARD-bank card
        /// </summary>
        public string EntryType { get; set; }

        /// <summary>
        /// Transfer amount, in cents
        /// </summary>
        [BindNever]
        public long Amount { get; set; }

        /// <summary>
        /// Three-letter currency code, RMB: CNY
        /// </summary>
        [BindNever]
        public string Currency { get; set; }

        /// <summary>
        /// Payee account number
        /// </summary>
        [BindNever]
        public string AccountNo { get; set; }

        /// <summary>
        /// Payee name
        /// </summary>
        [BindNever]
        public string AccountName { get; set; }

        /// <summary>
        /// Payee bank name
        /// </summary>
        [BindNever]
        public string BankName { get; set; }

        /// <summary>
        /// Transfer remark
        /// </summary>
        [BindNever]
        public string TransferDesc { get; set; }

        /// <summary>
        /// Client IP
        /// </summary>
        [BindNever]
        public string ClientIp { get; set; }

        /// <summary>
        /// Transfer state: 0-created, 1-transferring, 2-success, 3-failed, 4-closed
        /// </summary>
        public byte? State { get; set; }

        /// <summary>
        /// Channel-specific extra parameters
        /// </summary>
        [BindNever]
        public string ChannelExtra { get; set; }

        /// <summary>
        /// Channel order number
        /// </summary>
        public string ChannelOrderNo { get; set; }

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
        /// Transfer success time
        /// </summary>
        [BindNever]
        public DateTime SuccessTime { get; set; }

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
