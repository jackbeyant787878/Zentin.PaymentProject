
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Zentin.Payment.Application.Contracts.Queries.Abstractions;

namespace Zentin.Payment.Application.Dto
{
    /// <summary>
    /// System operation log query
    /// </summary>
    public class SysLogQueryDto : DatePagedQuery
    {
        /// <summary>
        /// System user ID
        /// </summary>
        public long? UserId { get; set; }

        /// <summary>
        /// User name
        /// </summary>
        public string UserName { get; set; }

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
        [BindNever]
        public string MethodName { get; set; }

        /// <summary>
        /// Log type
        /// </summary>
        public byte? LogType { get; set; }

        /// <summary>
        /// Method description
        /// </summary>
        public string MethodRemark { get; set; }

        /// <summary>
        /// Request URL
        /// </summary>
        [BindNever]
        public string ReqUrl { get; set; }

        /// <summary>
        /// Operation request parameters
        /// </summary>
        [BindNever]
        public string OptReqParam { get; set; }

        /// <summary>
        /// Operation response result
        /// </summary>
        [BindNever]
        public string OptResInfo { get; set; }
    }
}
