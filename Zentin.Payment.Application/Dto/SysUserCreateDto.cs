using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace Zentin.Payment.Application.Dto
{
    /// <summary>
    /// System user create DTO
    /// </summary>
    public class SysUserCreateDto
    {
        /// <summary>
        /// Login username
        /// </summary>
        public string LoginUsername { get; set; }

        /// <summary>
        /// Real name
        /// </summary>
        public string Realname { get; set; }

        /// <summary>
        /// Mobile number
        /// </summary>
        public string Telphone { get; set; }

        /// <summary>
        /// Sex: 0-unknown, 1-male, 2-female
        /// </summary>
        public byte? Sex { get; set; }

        /// <summary>
        /// Avatar URL
        /// </summary>
        [BindNever]
        public string AvatarUrl { get; set; }

        /// <summary>
        /// Employee number
        /// </summary>
        public string UserNo { get; set; }

        /// <summary>
        /// Reserved security info
        /// </summary>
        public string SafeWord { get; set; }

        /// <summary>
        /// User type: 1-super admin, 2-normal operator, 3-merchant extender, 11-store manager, 12-store clerk
        /// </summary>
        public byte? UserType { get; set; }

        /// <summary>
        /// Entitlement config rules ["USER_TYPE_11_INIT", "STORE"]
        /// </summary>
        public List<string> EntRules { get; set; }

        /// <summary>
        /// Bound store IDs [1001, 1002]
        /// </summary>
        public List<long> BindStoreIds { get; set; }

        /// <summary>
        /// Invite code
        /// </summary>
        [BindNever]
        public string InviteCode { get; set; }

        /// <summary>
        /// Team ID
        /// </summary>
        public long? TeamId { get; set; }

        /// <summary>
        /// Whether team leader: 0-no, 1-yes
        /// </summary>
        public byte? IsTeamLeader { get; set; }

        /// <summary>
        /// State: 0-disabled, 1-enabled
        /// </summary>
        public byte? State { get; set; }

        /// <summary>
        /// Owning system: MGR-operating platform, AGENT-agent center, MCH-merchant center
        /// </summary>
        public string SysType { get; set; }

        /// <summary>
        /// Owning merchant ID / agent ID / 0 (platform)
        /// </summary>
        [BindNever]
        public string BelongInfoId { get; set; }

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
        public byte? IsNotify { get; set; }
    }
}
