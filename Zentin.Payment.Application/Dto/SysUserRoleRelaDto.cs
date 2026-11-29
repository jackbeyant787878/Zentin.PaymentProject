namespace Zentin.Payment.Application.Dto
{
    /// <summary>
    /// Operator <-> role relation
    /// </summary>
    public class SysUserRoleRelaDto
    {
        /// <summary>
        /// User ID
        /// </summary>
        public long UserId { get; set; }

        /// <summary>
        /// Role ID
        /// </summary>
        public string RoleId { get; set; }
    }
}
