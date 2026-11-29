

using Zentin.Payment.Application.Contracts;

namespace Zentin.Payment.Application.Dto
{
    /// <summary>
    /// QR code plate info
    /// </summary>
    public class QrCodeDto : ExtensibleDto
    {
        /// <summary>
        /// QR code plate ID
        /// </summary>
        public string QrcId { get; set; }

        /// <summary>
        /// QR code plate template ID
        /// </summary>
        public long? QrConstantshellId { get; set; }

        /// <summary>
        /// Batch ID
        /// </summary>
        public string BatchId { get; set; }

        /// <summary>
        /// Whether fixed amount: 0-any amount, 1-fixed amount
        /// </summary>
        public byte? FixedFlag { get; set; }

        /// <summary>
        /// Fixed amount
        /// </summary>
        public int? FixedPayAmount { get; set; }

        /// <summary>
        /// Entry page type: default-default (unspecified, depends on whether the QR code is bound on the WeChat side), h5-fixed H5 page, lite-fixed mini program page
        /// </summary>
        public string EntryPage { get; set; }

        /// <summary>
        /// Alipay pay way (effective only for H5 presentation)
        /// </summary>
        public string AlipayWayCode { get; set; }

        /// <summary>
        /// QR code plate alias
        /// </summary>
        public string QrcAlias { get; set; }

        /// <summary>
        /// QR code plate binding state: 0-unbound, 1-bound
        /// </summary>
        public byte? BindState { get; set; }

        /// <summary>
        /// Agent number
        /// </summary>
        public string AgentNo { get; set; }

        /// <summary>
        /// Merchant number
        /// </summary>
        public string MchNo { get; set; }

        /// <summary>
        /// App ID
        /// </summary>
        public string AppId { get; set; }

        /// <summary>
        /// Store ID
        /// </summary>
        public long? StoreId { get; set; }

        /// <summary>
        /// URL placeholder
        /// </summary>
        public string UrlPlaceholder { get; set; }

        /// <summary>
        /// State: 0-disabled, 1-enabled
        /// </summary>
        public byte? State { get; set; }

        /// <summary>
        /// Owning system: MGR-operating platform, AGENT-agent platform, MCH-merchant center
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
}
