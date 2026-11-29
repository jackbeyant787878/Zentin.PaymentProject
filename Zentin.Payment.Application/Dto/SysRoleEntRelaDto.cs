namespace Zentin.Payment.Application.Dto
{
    /// <summary>
    /// System role entitlement relate
    /// </summary>
    public class SysRoleEntRelaDto
    {
        /// <summary>
        /// Role ID
        /// </summary>
        public string RoleId { get; set; }

        /// <summary>
        /// Entitlement ID
        /// </summary>
        public string EntId { get; set; }

        public string EntIdListStr { get; set; }
    }
}
