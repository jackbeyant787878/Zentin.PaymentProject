using Microsoft.AspNetCore.Mvc.ModelBinding;
using Zentin.Payment.Application.Contracts.Queries.Abstractions;

namespace Zentin.Payment.Application.Dto
{
    /// <summary>
    /// Account bill query
    /// </summary>
    public class AccountBillQueryDto : DatePagedQuery
    {
        /// <summary>
        /// Sequence number
        /// </summary>
        public long? Id { get; set; }

        /// <summary>
        /// Bill ID
        /// </summary>
        public string BillId { get; set; }

        /// <summary>
        /// PLATFORM_PROFIT - platform profit account, PLATFORM_INACCOUNT - platform incoming account, or agent ID
        /// </summary>
        public string InfoId { get; set; }

        /// <summary>
        /// Platform or agent name
        /// </summary>
        [BindNever]
        public string InfoName { get; set; }

        /// <summary>
        /// PLATFORM - operating platform, AGENT - agent
        /// </summary>
        public string InfoType { get; set; }

        /// <summary>
        /// Business type: 1-order commission calculation, 2-refund netting, 3-commission withdrawal, 4-manual adjustment
        /// </summary>
        public byte? BizType { get; set; }

        /// <summary>
        /// Account type: 1-wallet account, 2-in-transit account
        /// </summary>
        public byte? AccountType { get; set; }

        /// <summary>
        /// Related order type: 1-pay order, 2-refund order, 3-withdrawal request order
        /// </summary>
        [BindNever]
        public byte? RelaBizOrderType { get; set; }

        /// <summary>
        /// Related order ID
        /// </summary>
        public string RelaBizOrderId { get; set; }

        /// <summary>
        /// Bill remark
        /// </summary>
        [BindNever]
        public string Remark { get; set; }
    }
}
