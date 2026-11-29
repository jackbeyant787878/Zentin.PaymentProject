namespace Zentin.Payment.Application.Dto
{
    /// <summary>
    /// Merchant info create DTO
    /// </summary>
    public class MchInfoCreateDto : MchInfoDto
    {
        /// <summary>
        /// Login username
        /// </summary>
        public string LoginUsername { get; set; }

        /// <summary>
        /// Password type
        /// </summary>
        public string PasswordType { get; set; }

        /// <summary>
        /// Login password
        /// </summary>
        public string LoginPassword { get; set; }

        /// <summary>
        /// Whether to send an activation notification
        /// </summary>
        public byte IsNotify { get; set; }
    }
}
