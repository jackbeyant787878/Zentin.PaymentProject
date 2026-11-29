namespace Zentin.Payment.Application.Dto
{
    /// <summary>
    /// System user modify DTO
    /// </summary>
    public class SysUserModifyDto : SysUserCreateDto
    {
        /// <summary>
        /// System user ID
        /// </summary>
        public long? SysUserId { get; set; }

        /// <summary>
        /// Default password
        /// </summary>
        public bool? DefaultPass { get; set; }

        /// <summary>
        /// Reset password
        /// </summary>
        public bool? ResetPass { get; set; }

        /// <summary>
        /// Confirm password
        /// </summary>
        public string ConfirmPwd { get; set; }

        /// <summary>
        /// Current system user ID
        /// </summary>
        public long? CurrentSysUserId { get; set; }
    }
}
