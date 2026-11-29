
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Zentin.Payment.Application.Contracts.Queries.Abstractions;

namespace Zentin.Payment.Application.Dto
{
    /// <summary>
    /// Merchant division receiver account binding query
    /// </summary>
    public class MchDivisionReceiverQueryDto : PagedQuery
    {
        /// <summary>
        /// Division receiver ID
        /// </summary>
        public long? ReceiverId { get; set; }

        /// <summary>
        /// Receiver account alias
        /// </summary>
        public string ReceiverAlias { get; set; }

        /// <summary>
        /// Group ID (for merchant API convenience)
        /// </summary>
        public long? ReceiverGroupId { get; set; }

        /// <summary>
        /// Group name
        /// </summary>
        public string ReceiverGroupName { get; set; }

        /// <summary>
        /// Merchant number
        /// </summary>
        public string MchNo { get; set; }

        /// <summary>
        /// ISV number
        /// </summary>
        [BindNever]
        public string IsvNo { get; set; }

        /// <summary>
        /// App ID
        /// </summary>
        public string AppId { get; set; }

        /// <summary>
        /// Pay interface code
        /// </summary>
        public string IfCode { get; set; }

        /// <summary>
        /// Division receiver account type: 0-individual (personal), 1-merchant (corporate)
        /// </summary>
        [BindNever]
        public byte AccType { get; set; }

        /// <summary>
        /// Division receiver account
        /// </summary>
        [BindNever]
        public string AccNo { get; set; }

        /// <summary>
        /// Division receiver account name
        /// </summary>
        [BindNever]
        public string AccName { get; set; }

        /// <summary>
        /// Division relation type (refer to WeChat), e.g. SERVICE_PROVIDER
        /// </summary>
        [BindNever]
        public string RelationType { get; set; }

        /// <summary>
        /// Required when custom is selected; otherwise the corresponding name
        /// </summary>
        [BindNever]
        public string RelationTypeName { get; set; }

        /// <summary>
        /// Division ratio
        /// </summary>
        [BindNever]
        public decimal DivisionProfit { get; set; }

        /// <summary>
        /// Division state (local system state, does not call upstream binding): 1-normal division, 0-division paused
        /// </summary>
        public byte? State { get; set; }

        /// <summary>
        /// Upstream binding result, usually used to record binding errors for troubleshooting
        /// </summary>
        [BindNever]
        public string ChannelBindResult { get; set; }

        /// <summary>
        /// Channel extra info
        /// </summary>
        [BindNever]
        public string ChannelExtInfo { get; set; }

        /// <summary>
        /// Binding success time
        /// </summary>
        [BindNever]
        public DateTime BindSuccessTime { get; set; }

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
