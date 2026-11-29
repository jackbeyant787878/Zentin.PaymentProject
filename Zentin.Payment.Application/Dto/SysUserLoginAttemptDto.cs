namespace Zentin.Payment.Application.Dto
{
    /// <summary>
    /// System user login attempt record
    /// </summary>
    public class SysUserLoginAttemptDto
    {
        /// <summary>
        /// ID
        /// </summary>
        public long? Id { get; set; }

        /// <summary>
        /// User ID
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
        /// IP address
        /// </summary>
        public string IpAddress { get; set; }

        /// <summary>
        /// Login success
        /// </summary>
        public bool Success { get; set; }

        /// <summary>
        /// Owning system: MGR-operating platform, AGENT-agent platform, MCH-merchant center
        /// </summary>
        public string SysType { get; set; }

        /// <summary>
        /// Attempt time
        /// </summary>
        public DateTime AttemptTime { get; set; }
    }
}
