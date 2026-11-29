

using Zentin.Payment.Application.Contracts;

namespace Zentin.Payment.Application.Dto
{
    /// <summary>
    /// System config
    /// </summary>
    public class SysConfigDto : ExtensibleDto
    {
        /// <summary>
        /// Config key
        /// </summary>
        public string ConfigKey { get; set; }

        /// <summary>
        /// Config name
        /// </summary>
        public string ConfigName { get; set; }

        /// <summary>
        /// Description
        /// </summary>
        public string ConfigDesc { get; set; }

        /// <summary>
        /// Group key
        /// </summary>
        public string GroupKey { get; set; }

        /// <summary>
        /// Group name
        /// </summary>
        public string GroupName { get; set; }

        /// <summary>
        /// Config value
        /// </summary>
        public string ConfigVal { get; set; }

        /// <summary>
        /// Type: text-input box, textarea-multiline text, uploadImg-image upload, switch-toggle
        /// </summary>
        public string Type { get; set; }

        /// <summary>
        /// Owning system: MGR-operating platform, AGENT-agent platform, MCH-merchant center
        /// </summary>
        public string SysType { get; set; }

        /// <summary>
        /// Owning merchant ID / agent ID / 0 (platform)
        /// </summary>
        public string BelongInfoId { get; set; }

        /// <summary>
        /// Display order
        /// </summary>
        public long SortNum { get; set; }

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
