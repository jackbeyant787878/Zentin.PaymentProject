
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Zentin.Payment.Application.Contracts.Queries.Abstractions;

namespace Zentin.Payment.Application.Dto
{
    /// <summary>
    /// Division record query
    /// </summary>
    public class PayOrderDivisionRecordQueryDto : DatePagedQuery
    {
        /// <summary>
        /// Division record ID
        /// </summary>
        [BindNever]
        public long RecordId { get; set; }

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
        public byte MchType { get; set; }

        /// <summary>
        /// Pay interface code
        /// </summary>
        public string IfCode { get; set; }

        /// <summary>
        /// Pay order ID
        /// </summary>
        public string PayOrderId { get; set; }

        /// <summary>
        /// Channel pay order number of the pay order
        /// </summary>
        [BindNever]
        public string PayOrderChannelOrderNo { get; set; }

        /// <summary>
        /// Order amount, in cents
        /// </summary>
        [BindNever]
        public long PayOrderAmount { get; set; }

        /// <summary>
        /// Actual division amount of the order, in cents (order amount - merchant fee - refunded amount)
        /// </summary>
        public long PayOrderDivisionAmount { get; set; }

        /// <summary>
        /// System division batch order ID
        /// </summary>
        [BindNever]
        public string BatchOrderId { get; set; }

        /// <summary>
        /// Upstream division batch order ID
        /// </summary>
        [BindNever]
        public string ChannelBatchOrderId { get; set; }

        /// <summary>
        /// State: 0-pending division, 1-division success, 2-division failed
        /// </summary>
        public byte State { get; set; }

        /// <summary>
        /// Upstream response payload
        /// </summary>
        [BindNever]
        public string ChannelRespResult { get; set; }

        /// <summary>
        /// Account snapshot: division receiver ID
        /// </summary>
        public long? ReceiverId { get; set; }

        /// <summary>
        /// Account snapshot: group ID (for merchant API convenience)
        /// </summary>
        public long? ReceiverGroupId { get; set; }

        /// <summary>
        /// Account snapshot: division receiver alias
        /// </summary>
        [BindNever]
        public string ReceiverAlias { get; set; }

        /// <summary>
        /// Account snapshot: division receiver account type: 0-individual, 1-merchant
        /// </summary>
        [BindNever]
        public byte AccType { get; set; }

        /// <summary>
        /// Account snapshot: division receiver account
        /// </summary>
        public string AccNo { get; set; }

        /// <summary>
        /// Account snapshot: division receiver account name
        /// </summary>
        [BindNever]
        public string AccName { get; set; }

        /// <summary>
        /// Account snapshot: division relation type (refer to WeChat), e.g. SERVICE_PROVIDER
        /// </summary>
        [BindNever]
        public string RelationType { get; set; }

        /// <summary>
        /// Account snapshot: required when custom is selected; otherwise the corresponding name
        /// </summary>
        [BindNever]
        public string RelationTypeName { get; set; }

        /// <summary>
        /// Account snapshot: configured actual division ratio
        /// </summary>
        [BindNever]
        public decimal DivisionProfit { get; set; }

        /// <summary>
        /// Calculated division amount for this receiver, in cents
        /// </summary>
        [BindNever]
        public long CalDivisionAmount { get; set; }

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
