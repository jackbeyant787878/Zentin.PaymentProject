namespace Zentin.Payment.Application.Dto
{
    /// <summary>
    /// ISV info
    /// </summary>
    public class IsvInfoDto
    {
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
        /// Contact name
        /// </summary>
        public string ContactName { get; set; }

        /// <summary>
        /// Contact mobile number
        /// </summary>
        public string ContactTel { get; set; }

        /// <summary>
        /// Contact email
        /// </summary>
        public string ContactEmail { get; set; }

        /// <summary>
        /// State: 0-disabled, 1-normal
        /// </summary>
        public byte State { get; set; }

        /// <summary>
        /// Remark
        /// </summary>
        public string Remark { get; set; }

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
