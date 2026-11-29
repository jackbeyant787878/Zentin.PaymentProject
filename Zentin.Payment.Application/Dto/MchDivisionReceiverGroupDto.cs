

using Zentin.Payment.Application.Contracts;

namespace Zentin.Payment.Application.Dto
{
    /// <summary>
    /// Division receiver group
    /// </summary>
    public class MchDivisionReceiverGroupDto : ExtensibleDto
    {
        /// <summary>
        /// Group ID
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
        /// Auto division group (when the order division mode is auto division, this group performs the division logic) 0-no 1-yes
        /// </summary>
        public byte AutoDivisionFlag { get; set; }

        /// <summary>
        /// Creator user ID
        /// </summary>
        public long CreatedUid { get; set; }

        /// <summary>
        /// Creator name
        /// </summary>
        public string CreatedBy { get; set; }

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
