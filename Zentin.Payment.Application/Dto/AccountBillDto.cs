namespace Zentin.Payment.Application.Dto
{
    /// <summary>
    /// Account bill record
    /// </summary>
    public class AccountBillDto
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
        public string InfoName { get; set; }

        /// <summary>
        /// PLATFORM - operating platform, AGENT - agent
        /// </summary>
        public string InfoType { get; set; }

        /// <summary>
        /// Balance before change, in cents
        /// </summary>
        public long BeforeBalance { get; set; }

        /// <summary>
        /// Change amount, in cents
        /// </summary>
        public long ChangeAmount { get; set; }

        /// <summary>
        /// Balance after change, in cents
        /// </summary>
        public long AfterBalance { get; set; }

        /// <summary>
        /// Business type: 1-order commission calculation, 2-refund netting, 3-commission withdrawal, 4-manual adjustment
        /// </summary>
        public byte BizType { get; set; }

        /// <summary>
        /// Account type: 1-wallet account, 2-in-transit account
        /// </summary>
        public byte AccountType { get; set; }

        /// <summary>
        /// Related order type: 1-pay order, 2-refund order, 3-withdrawal request order
        /// </summary>
        public byte RelaBizOrderType { get; set; }

        /// <summary>
        /// Related order ID
        /// </summary>
        public string RelaBizOrderId { get; set; }

        /// <summary>
        /// Bill remark
        /// </summary>
        public string Remark { get; set; }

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
