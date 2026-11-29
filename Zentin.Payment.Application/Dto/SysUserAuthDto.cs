namespace Zentin.Payment.Application.Dto
{
    /// <summary>
    /// System user auth
    /// </summary>
    public class SysUserAuthDto
    {
        /// <summary>
        /// ID
        /// </summary>
        public long? AuthId { get; set; }

        /// <summary>
        /// user_id
        /// </summary>
        public long UserId { get; set; }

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
        /// salt
        /// </summary>
        public string Salt { get; set; }

        /// <summary>
        /// Owning system: MGR-operating platform, AGENT-agent center, MCH-merchant center
        /// </summary>
        public string SysType { get; set; }
    }
}
