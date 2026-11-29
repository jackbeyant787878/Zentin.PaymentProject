

using Zentin.Payment.Application.Contracts;

namespace Zentin.Payment.Application.Dto
{
    /// <summary>
    /// Pay interface config parameters
    /// </summary>
    public class PayInterfaceConfigDto : ExtensibleDto
    {
        /// <summary>
        /// ID
        /// </summary>
        public long? Id { get; set; }

        /// <summary>
        /// Account type: ISV-ISV, ISV_OAUTH2-ISV oauth2, AGENT-agent, MCH_APP-merchant app, MCH_APP_OAUTH2-merchant app oauth2
        /// </summary>
        public string InfoType { get; set; }

        /// <summary>
        /// ISV or merchant number
        /// </summary>
        public string InfoId { get; set; }

        /// <summary>
        /// Pay interface
        /// </summary>
        public string IfCode { get; set; }

        /// <summary>
        /// Interface config parameters, JSON string
        /// </summary>
        public string IfParams { get; set; }

        /// <summary>
        /// Settlement cycle (calendar days)
        /// </summary>
        public byte SettHoldDay { get; set; }

        /// <summary>
        /// Pay interface fee rate
        /// </summary>
        public decimal? IfRate { get; set; }

        /// <summary>
        /// Whether applyment is enabled: 0-off, 1-on
        /// </summary>
        public byte IsOpenApplyment { get; set; }

        /// <summary>
        /// Whether withdrawal is enabled: 0-off, 1-on
        /// </summary>
        public byte IsOpenCashout { get; set; }

        /// <summary>
        /// Whether bill checking is enabled: 0-off, 1-on
        /// </summary>
        public byte IsOpenCheckBill { get; set; }

        /// <summary>
        /// Sub-merchants excluded from bill checking
        /// </summary>
        public string IgnoreCheckBillMchNos { get; set; }

        /// <summary>
        /// OAuth2 config ID
        /// </summary>
        public string Oauth2InfoId { get; set; }

        /// <summary>
        /// State: 0-disabled, 1-enabled
        /// </summary>
        public byte State { get; set; }

        /// <summary>
        /// Remark
        /// </summary>
        public string Remark { get; set; }

        /// <summary>
        /// Creator user ID
        /// </summary>
        public long? CreatedUid { get; set; }

        /// <summary>
        /// Creator name
        /// </summary>
        public string CreatedBy { get; set; }

        /// <summary>
        /// Created time
        /// </summary>
        public DateTime? CreatedAt { get; set; }

        /// <summary>
        /// Updater user ID
        /// </summary>
        public long? UpdatedUid { get; set; }

        /// <summary>
        /// Updater name
        /// </summary>
        public string UpdatedBy { get; set; }

        /// <summary>
        /// Updated time
        /// </summary>
        public DateTime? UpdatedAt { get; set; }

        /// <summary>
        /// Type: 1-normal merchant, 2-special merchant (ISV mode)
        /// </summary>
        public byte? MchType { get; set; }
    }
}
