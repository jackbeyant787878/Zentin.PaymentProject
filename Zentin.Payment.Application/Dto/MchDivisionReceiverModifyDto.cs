namespace Zentin.Payment.Application.Dto
{
    /// <summary>
    /// Merchant division receiver account binding modify DTO
    /// </summary>
    public class MchDivisionReceiverModifyDto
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
        /// Division ratio
        /// </summary>
        public decimal? DivisionProfit { get; set; }

        /// <summary>
        /// Division state (local system state, does not call upstream binding): 1-normal division, 0-division paused
        /// </summary>
        public byte State { get; set; }
    }
}
