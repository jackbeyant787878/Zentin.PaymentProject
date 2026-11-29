
using Newtonsoft.Json.Linq;
using Zentin.Payment.Application.Contracts;

namespace Zentin.Payment.Application.Dto
{
    /// <summary>
    /// Merchant app
    /// </summary>
    public class MchAppDto : ExtensibleDto
    {
        /// <summary>
        /// App ID
        /// </summary>
        public string AppId { get; set; }

        /// <summary>
        /// App name
        /// </summary>
        public string AppName { get; set; }

        /// <summary>
        /// Merchant number
        /// </summary>
        public string MchNo { get; set; }

        /// <summary>
        /// App state: 0-disabled, 1-normal
        /// </summary>
        public byte State { get; set; }

        /// <summary>
        /// Whether default: 0-no, 1-yes
        /// </summary>
        public byte DefaultFlag { get; set; }

        /// <summary>
        /// Supported signature types ["MD5", "RSA2"]
        /// </summary>
        public JArray AppSignType { get; set; }

        /// <summary>
        /// App private key
        /// </summary>
        public string AppSecret { get; set; }

        /// <summary>
        /// RSA2 app public key
        /// </summary>
        public string AppRsa2PublicKey { get; set; }

        /// <summary>
        /// Remark
        /// </summary>
        public string Remark { get; set; }

        /// <summary>
        /// Creator user ID
        /// </summary>
        public long CreatedUid { get; set; }

        /// <summary>
        /// Creator name
        /// </summary>
        public string CreatedBy { get; set; }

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
