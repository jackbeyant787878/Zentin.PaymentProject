namespace Zentin.Payment.Application.Dto
{
    /// <summary>
    /// System operation log
    /// </summary>
    public class SysLogDto
    {
        /// <summary>
        /// ID
        /// </summary>
        public long? SysLogId { get; set; }

        /// <summary>
        /// System user ID
        /// </summary>
        public long? UserId { get; set; }

        /// <summary>
        /// User name
        /// </summary>
        public string UserName { get; set; }

        /// <summary>
        /// Browser
        /// </summary>
        public string Browser { get; set; }

        /// <summary>
        /// Operating system
        /// </summary>
        public string Os { get; set; }

        /// <summary>
        /// Device
        /// </summary>
        public string Device { get; set; }

        /// <summary>
        /// Browser info
        /// </summary>
        public string BrowserInfo { get; set; }

        /// <summary>
        /// User IP
        /// </summary>
        public string UserIp { get; set; }

        /// <summary>
        /// Owning system: MGR-operating platform, AGENT-agent center, MCH-merchant center
        /// </summary>
        public string SysType { get; set; }

        /// <summary>
        /// Method name
        /// </summary>
        public string MethodName { get; set; }

        /// <summary>
        /// Log type
        /// </summary>
        public byte LogType { get; set; }

        /// <summary>
        /// Method description
        /// </summary>
        public string MethodRemark { get; set; }

        /// <summary>
        /// Request URL
        /// </summary>
        public string ReqUrl { get; set; }

        /// <summary>
        /// Request method
        /// </summary>
        public string ReqMethod { get; set; }

        /// <summary>
        /// Operation request parameters
        /// </summary>
        public string OptReqParam { get; set; }

        /// <summary>
        /// Operation response result
        /// </summary>
        public string OptResInfo { get; set; }

        /// <summary>
        /// Elapsed time (milliseconds)
        /// </summary>
        public long? ElapsedMs { get; set; }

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
