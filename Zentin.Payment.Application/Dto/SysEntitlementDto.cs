namespace Zentin.Payment.Application.Dto
{
    public class SysEntitlementDto
    {
        /// <summary>
        /// Entitlement ID [ENT_module_submodule_action], eg: ENT_ROLE_LIST_ADD
        /// </summary>
        public string EntId { get; set; }

        /// <summary>
        /// Entitlement name
        /// </summary>
        public string EntName { get; set; }

        /// <summary>
        /// Menu icon
        /// </summary>
        public string MenuIcon { get; set; }

        /// <summary>
        /// Menu URI / route path
        /// </summary>
        public string MenuUri { get; set; }

        /// <summary>
        /// Component name (for front-end/back-end separation)
        /// </summary>
        public string ComponentName { get; set; }

        /// <summary>
        /// Entitlement type: ML-left-side menu, MO-other menu, PB-page/button
        /// </summary>
        public string EntType { get; set; }

        /// <summary>
        /// Quick start menu: 0-no, 1-yes
        /// </summary>
        public byte? QuickJump { get; set; }

        /// <summary>
        /// Entitlement match rule
        /// </summary>
        public EntMatchRule MatchRule { get; set; }

        /// <summary>
        /// State: 0-disabled, 1-enabled
        /// </summary>
        public byte? State { get; set; }

        /// <summary>
        /// Parent ID
        /// </summary>
        public string Pid { get; set; }

        /// <summary>
        /// Sort field, rule: ascending
        /// </summary>
        public int? EntSort { get; set; }

        /// <summary>
        /// Owning system: MGR-operating platform, AGENT-agent center, MCH-merchant center
        /// </summary>
        public string SysType { get; set; }

        /// <summary>
        /// Created time
        /// </summary>
        public DateTime? CreatedAt { get; set; }

        /// <summary>
        /// Updated time
        /// </summary>
        public DateTime? UpdatedAt { get; set; }

        /// <summary>
        /// Match rule
        /// </summary>
        public class EntMatchRule
        {

            /// <summary>
            /// Extender user
            /// </summary>
            public bool? EpUserEnt { get; set; }

            /// <summary>
            /// User entitlement rules
            /// ["USER_TYPE_11_INIT","USER_TYPE_12_INIT"]
            /// USER_TYPE_11_INIT-store manager default entitlements
            /// STORE-store management entitlement
            /// USER_TYPE_12_INIT-store clerk default entitlements
            /// QUICK_PAY-quick cashier entitlement
            /// REFUND-refund entitlement
            /// DEVICE-device management entitlement
            /// STATS-statistics report entitlement
            /// </summary>
            public List<string> UserEntRules { get; set; }

            /// <summary>
            /// Quick cashier config
            /// </summary>
            public bool? MchSelfCashierEnt { get; set; }

            /// <summary>
            /// Merchant member
            /// </summary>
            public bool? MchMemberEnt { get; set; }

            /// <summary>
            /// Merchant type: 1-normal merchant, 2-special merchant (ISV mode)
            /// </summary>
            public byte? MchType { get; set; }

            /// <summary>
            /// Merchant level
            /// ["M1"]
            /// M0-simple mode (simplified UI, basic collection only)
            /// M1-advanced mode (supports API calls, app config, division and transfer features)
            /// </summary>
            public List<string> MchLevelArray { get; set; }
        }
    }
}
