

using Zentin.Payment.Application.Contracts.Queries.Abstractions;

namespace Zentin.Payment.Application.Dto
{
    /// <summary>
    /// QR code plate query
    /// </summary>
    public class QrCodeQueryDto : DatePagedQuery
    {
        /// <summary>
        /// QR code plate ID
        /// </summary>
        public string QrcId { get; set; }

        /// <summary>
        /// Batch ID
        /// </summary>
        public string BatchId { get; set; }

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
        /// State: 0-disabled, 1-enabled
        /// </summary>
        public byte? State { get; set; }
    }
}
