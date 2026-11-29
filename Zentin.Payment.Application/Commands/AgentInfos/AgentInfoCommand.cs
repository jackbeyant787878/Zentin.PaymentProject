
using Zentin.Payment.Application.Contracts.Commands;

namespace Zentin.Payment.Application.Commands.AgentInfos
{
    public abstract class AgentInfoCommand : CommandBase
    {
        /// <summary>
        /// Agent number
        /// </summary>
        public string AgentNo { get; set; }

        /// <summary>
        /// Agent name
        /// </summary>
        public string AgentName { get; set; }

        /// <summary>
        /// Agent short name
        /// </summary>
        public string AgentShortName { get; set; }

        /// <summary>
        /// Agent type: 1-individual, 2-enterprise
        /// </summary>
        public byte AgentType { get; set; }

        /// <summary>
        /// Level: 1-first tier, 2-second tier, 3-third tier ...
        /// </summary>
        public byte Level { get; set; }

        /// <summary>
        /// Parent agent number
        /// </summary>
        public string Pid { get; set; }

        /// <summary>
        /// ISV number
        /// </summary>
        public string IsvNo { get; set; }

        /// <summary>
        /// Contact name
        /// </summary>
        public string ContactName { get; set; }

        /// <summary>
        /// Contact mobile number
        /// </summary>
        public string ContactTel { get; set; }

        /// <summary>
        /// Contact email
        /// </summary>
        public string ContactEmail { get; set; }

        /// <summary>
        /// Whether developing sub-agents is allowed: 0-no, 1-yes
        /// </summary>
        public byte AddAgentFlag { get; set; }

        /// <summary>
        /// Payment password
        /// </summary>
        public string Sipw { get; set; }

        /// <summary>
        /// State: 0-disabled, 1-active
        /// </summary>
        public byte State { get; set; }

        /// <summary>
        /// Remark
        /// </summary>
        public string Remark { get; set; }

        /// <summary>
        /// Initial user ID (the user allowed to log in for the agent when the agent is created)
        /// </summary>
        public long InitUserId { get; set; }

        /// <summary>
        /// Account type: ALIPAY_CASH-Alipay transfer, WX_CASH-WeChat balance, BANK_CARD-bank card
        /// </summary>
        public string SettAccountType { get; set; }

        /// <summary>
        /// Settlement account name
        /// </summary>
        public string SettAccountName { get; set; }

        /// <summary>
        /// Settlement contact mobile number
        /// </summary>
        public string SettAccountTelphone { get; set; }

        /// <summary>
        /// Settlement account number
        /// </summary>
        public string SettAccountNo { get; set; }

        /// <summary>
        /// Bank name
        /// </summary>
        public string SettAccountBank { get; set; }

        /// <summary>
        /// Withdrawal config type: 1-system default, 2-custom
        /// </summary>
        public byte CashoutFeeRuleType { get; set; }

        /// <summary>
        /// Withdrawal fee rule
        /// </summary>
        public string CashoutFeeRule { get; set; }

        /// <summary>
        /// Business license photo
        /// </summary>
        public string LicenseImg { get; set; }

        /// <summary>
        /// Account opening permit photo
        /// </summary>
        public string PermitImg { get; set; }

        /// <summary>
        /// Business license photo
        /// </summary>
        public string Idcard1Img { get; set; }

        /// <summary>
        /// Business license photo
        /// </summary>
        public string Idcard2Img { get; set; }

        /// <summary>
        /// Business license photo
        /// </summary>
        public string IdcardInHandImg { get; set; }

        /// <summary>
        /// Business license photo
        /// </summary>
        public string BankCardImg { get; set; }

        /// <summary>
        /// Unavailable amount
        /// </summary>
        public long UnAmount { get; set; }

        /// <summary>
        /// Wallet balance
        /// </summary>
        public long BalanceAmount { get; set; }

        /// <summary>
        /// In-flight commission
        /// </summary>
        public long AuditProfitAmount { get; set; }

        /// <summary>
        /// Frozen amount
        /// </summary>
        public long FreezeAmount { get; set; }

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
