using Zentin.Payment.Application.Contracts;
namespace Zentin.Payment.Application.Dto
{
    public class SysUserAuthInfoDto : ExtensibleDto
    {
        /// <summary>
        /// System user ID
        /// </summary>
        public long SysUserId { get; set; }

        /// <summary>
        /// Login username
        /// </summary>
        public string LoginUsername { get; set; }

        /// <summary>
        /// Real name
        /// </summary>
        public string Realname { get; set; }

        /// <summary>
        /// Short name
        /// </summary>
        public string ShortName { get; set; }

        /// <summary>
        /// Merchant type: 1-normal merchant, 2-special merchant (ISV mode)
        /// </summary>
        public byte? MchType { get; set; }

        /// <summary>
        /// Merchant level: M0-simple mode (simplified UI, basic collection only), M1-advanced mode (supports API calls, app config, division and transfer features)
        /// </summary>
        public string MchLevel { get; set; }

        /// <summary>
        /// Mobile number
        /// </summary>
        public string Telphone { get; set; }

        /// <summary>
        /// Sex: 0-unknown, 1-male, 2-female
        /// </summary>
        public byte Sex { get; set; }

        /// <summary>
        /// Avatar URL
        /// </summary>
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
        /// Initial user
        /// </summary>
        public bool InitUser { get; set; }

        /// <summary>
        /// Whether super admin (super admin has all entitlements): 0-no, 1-yes
        /// </summary>
        public byte IsAdmin { get; set; }

        /// <summary>
        /// User type: 1-super admin, 2-normal operator, 3-merchant extender, 11-store manager, 12-store clerk
        /// </summary>
        public byte UserType { get; set; }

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
        public byte State { get; set; }

        /// <summary>
        /// Owning system: MGR-operating platform, AGENT-agent center, MCH-merchant center
        /// </summary>
        public string SysType { get; set; }

        /// <summary>
        /// Identity type: 1-nickname, 2-mobile number, 3-email, 10-WeChat, 11-QQ, 12-Alipay, 13-Weibo
        /// </summary>
        public byte IdentityType { get; set; }

        /// <summary>
        /// Auth identifier (username | open_id)
        /// </summary>
        public string Identifier { get; set; }

        /// <summary>
        /// Password credential
        /// </summary>
        public string Credential { get; set; }

        /// <summary>
        /// Owning merchant ID / agent ID / 0 (platform)
        /// </summary>
        public string BelongInfoId { get; set; }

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
