
using Newtonsoft.Json.Linq;
using Zentin.Payment.Application.Contracts;
using Zentin.Payment.Common.Response;

namespace Zentin.Payment.Application.Dto
{
    /// <summary>
    /// QR code plate template info
    /// </summary>
    public class QrCodeShellDto : ExtensibleDto
    {
        /// <summary>
        /// QR code plate template ID
        /// </summary>
        public long? Id { get; set; }

        /// <summary>
        /// Style code: shellA, shellB
        /// </summary>
        public string StyleCode { get; set; }

        /// <summary>
        /// Template alias
        /// </summary>
        public string ShellAlias { get; set; }

        /// <summary>
        /// Template config info, JSON string
        /// </summary>
        public JObject ConfigInfo { get; set; }

        /// <summary>
        /// State: 0-disabled, 1-enabled
        /// </summary>
        public byte State { get; set; }

        /// <summary>
        /// Owning system: MGR-operating platform, AGENT-agent center, MCH-merchant center
        /// </summary>
        public string SysType { get; set; }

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

    public class QrCodeConfigInfo
    {
        public List<QrCodePayType> PayTypeList { get; set; }
        public bool ShowIdFlag { get; set; }
        public string CustomBgColor { get; set; }
        public string BgColor { get; set; }
        public string QrInnerImgUrl { get; set; }
        public string LogoImgUrl { get; set; }
    }
}
