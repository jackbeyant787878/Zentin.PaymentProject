namespace Zentin.Payment.Common.Constant
{
    public class Constants
    {
        /// <summary>
        /// Login image captcha cache TTL, unit: seconds
        /// </summary>
        public const int VERCODE_CACHE_TIME = 60;

        /// <summary>
        /// Login QR code cache TTL, unit: seconds
        /// </summary>
        public const int LOGIN_QR_CACHE_TIME = 60;

        /// <summary>
        /// SMS verification code cache TTL, unit: seconds
        /// </summary>
        public const int SMSCODE_CACHE_TIME = 60;

        /// <summary>
        /// System type definitions
        /// </summary>
        public interface SYS_TYPE
        {
            public const string MCH = "MCH";
            public const string AGENT = "AGENT";
            public const string MGR = "MGR";
        }

        /// <summary>
        /// SMS type definitions
        /// </summary>
        public interface SMS_TYPE
        {
            /// <summary>
            /// Login verification code
            /// </summary>
            public const string AUTH = "auth";
            /// <summary>
            /// Registration verification code
            /// </summary>
            public const string REGISTER = "register";
            /// <summary>
            /// Password retrieval verification code
            /// </summary>
            public const string RETRIEVE = "retrieve";
        }

        public interface BASE_BELONG_INFO_ID
        {
            public const string MGR = "0";
            public const string AGENT = "A0000000000";
            public const string MCH = "M0000000000";
        }

        /** yes or no **/
        public const byte NO = 0;
        public const byte YES = 1;

        #region Common: enabled / disabled 
        /// <summary>
        /// Normal
        /// </summary>
        public const int PUB_USABLE = 1;
        /// <summary>
        /// Disabled
        /// </summary>
        public const int PUB_DISABLE = 0;
        #endregion

        public interface PAY_ORDER_PROFIT_INFO_TYPE
        {
            /// <summary>
            /// Operations platform
            /// </summary>
            public const string PLATFORM = "PLATFORM";
            /// <summary>
            /// <summary>
            /// Agent
            /// </summary>
            public const string AGENT = "AGENT";
        }
        public interface PAY_ORDER_PROFIT_INFO_ID
        {
            /// <summary>
            /// Operations platform profit account
            /// </summary>
            public const string PLATFORM_PROFIT = "PLATFORM_PROFIT";
            /// <summary>
            /// <summary>
            /// Operations platform incoming account
            /// </summary>
            public const string PLATFORM_INACCOUNT = "PLATFORM_INACCOUNT";
        }

        #region Account types: 1-ISV 2-merchant 3-merchant app
        /// <summary>
        /// Account type
        /// </summary>
        public interface INFO_TYPE
        {
            /// <summary>
            /// ISV
            /// </summary>
            public const string ISV = "ISV";
            /// <summary>
            /// ISV oauth2
            /// </summary>
            public const string ISV_OAUTH2 = "ISV_OAUTH2";
            /// <summary>
            /// Merchant
            /// </summary>
            public const string MCH = "MCH";
            /// <summary>
            /// Merchant app
            /// </summary>
            public const string MCH_APP = "MCH_APP";
            /// <summary>
            /// Merchant onboarding
            /// </summary>
            public const string MCH_APPLY = "MCH_APPLY";
            /// <summary>
            /// Merchant app oauth2
            /// </summary>
            public const string MCH_APP_OAUTH2 = "MCH_APP_OAUTH2";
            /// <summary>
            /// Agent
            /// </summary>
            public const string AGENT = "AGENT";
        }
        #endregion

        #region Config types: ISVCOST-ISV floor price, AGENTRATE-agent rate, AGENTDEF-agent default rate, MCHAPPLYDEF-merchant onboarding default rate, MCHRATE-merchant rate
        /// <summary>
        /// Config type
        /// </summary>
        public interface CONFIG_TYPE
        {
            /// <summary>
            /// ISV floor price
            /// </summary>
            public const string ISVCOST = "ISVCOST";
            /// <summary>
            /// Agent rate
            /// </summary>
            public const string AGENTRATE = "AGENTRATE";
            /// <summary>
            /// Agent default rate
            /// </summary>
            public const string AGENTDEF = "AGENTDEF";
            /// <summary>
            /// Merchant onboarding default rate
            /// </summary>
            public const string MCHAPPLYDEF = "MCHAPPLYDEF";
            /// <summary>
            /// Merchant rate
            /// </summary>
            public const string MCHRATE = "MCHRATE";

            /// <summary>
            /// Read-only ISV floor price
            /// </summary>
            public const string READONLYISVCOST = "READONLYISVCOST";
            /// <summary>
            /// Read-only parent agent rate
            /// </summary>
            public const string READONLYPARENTAGENT = "READONLYPARENTAGENT";
            /// <summary>
            /// Read-only parent default rate
            /// </summary>
            public const string READONLYPARENTDEFRATE = "READONLYPARENTDEFRATE";
        }
        #endregion

        #region Config mode
        /// <summary>
        /// Config mode
        /// </summary>
        public interface CONFIG_MODE
        {
            /// <summary>
            /// Operations platform - ISV
            /// </summary>
            public const string MGR_ISV = "mgrIsv";
            /// <summary>
            /// Operations platform - agent
            /// </summary>
            public const string MGR_AGENT = "mgrAgent";
            /// <summary>
            /// Operations platform - merchant
            /// </summary>
            public const string MGR_MCH = "mgrMch";
            /// <summary>
            /// Operations platform - onboarding
            /// </summary>
            public const string MGR_APPLYMENT = "mgrApplyment";
            /// <summary>
            /// Agent system - sub-agent
            /// </summary>
            public const string AGENT_SUBAGENT = "agentSubagent";
            /// <summary>
            /// Agent system - merchant
            /// </summary>
            public const string AGENT_MCH = "agentMch";
            /// <summary>
            /// Agent system - Self [itself]
            /// </summary>
            public const string AGENT_SELF = "agentSelf";
            /// <summary>
            /// Agent system - onboarding
            /// </summary>
            public const string AGENT_APPLYMENT = "agentApplyment";
            /// <summary>
            /// Merchant system - SelfApp1 [own app (normal merchant)]
            /// </summary>
            public const string MCH_SELF_APP1 = "mchSelfApp1";
            /// <summary>
            /// Merchant system - SelfApp2 [own app (ISV sub-merchant)]
            /// </summary>
            public const string MCH_SELF_APP2 = "mchSelfApp2";
            /// <summary>
            /// Merchant system - onboarding
            /// </summary>
            public const string MCH_APPLYMENT = "mchApplyment";
        }
        #endregion

        #region Merchant types: 1-normal merchant 2-ISV sub-merchant
        /// <summary>
        /// Normal merchant
        /// </summary>
        public const byte MCH_TYPE_NORMAL = 1;
        /// <summary>
        /// ISV sub-merchant
        /// </summary>
        public const byte MCH_TYPE_ISVSUB = 2;
        #endregion

        #region Fee types: SINGLE-per-transaction rate, LEVEL-tiered rate
        /// <summary>
        /// Per-transaction rate
        /// </summary>
        public const string FEE_TYPE_SINGLE = "SINGLE";
        /// <summary>
        /// Tiered rate
        /// </summary>
        public const string FEE_TYPE_LEVEL = "LEVEL";
        #endregion

        #region Tiered modes: NORMAL-normal mode, UNIONPAY-UnionPay mode
        /// <summary>
        /// Normal mode
        /// </summary>
        public const string LEVEL_MODE_NORMAL = "NORMAL";
        /// <summary>
        /// UnionPay mode
        /// </summary>
        public const string LEVEL_MODE_UNIONPAY = "UNIONPAY";
        #endregion

        #region Bank card types: DEBIT-debit card (savings card), CREDIT-credit card
        /// <summary>
        /// Debit card (savings card)
        /// </summary>
        public const string BANK_CARD_TYPE_DEBIT = "DEBIT";
        /// <summary>
        /// Credit card
        /// </summary>
        public const string BANK_CARD_TYPE_CREDIT = "CREDIT";
        #endregion

        #region Agent types: 1-normal agent 2-ISV sub-agent
        /// <summary>
        /// Normal agent
        /// </summary>
        public const byte AGENT_TYPE_NORMAL = 1;
        /// <summary>
        /// ISV sub-agent
        /// </summary>
        public const byte AGENT_TYPE_ISVSUB = 2;
        #endregion

        #region Gender: 1-male, 2-female
        /// <summary>
        /// Unknown
        /// </summary>
        public const byte SEX_UNKNOWN = 0;
        /// <summary>
        /// Male
        /// </summary>
        public const byte SEX_MALE = 1;
        /// <summary>
        /// Female
        /// </summary>
        public const byte SEX_FEMALE = 2;
        #endregion

        /// <summary>
        /// Default male avatar URL
        /// </summary>
        public const string DEFAULT_MALE_AVATAR_URL = "https://jeequan.oss-cn-beijing.aliyuncs.com/jeepay/img/defava_m.png";

        /// <summary>
        /// Default female avatar URL
        /// </summary>
        public const string DEFAULT_FEMALE_AVATAR_URL = "https://jeequan.oss-cn-beijing.aliyuncs.com/jeepay/img/defava_f.png";

        /// <summary>
        /// User type
        /// </summary>
        public interface USER_TYPE
        {
            /// <summary>
            /// Super administrator
            /// </summary>
            public const byte ADMIN = 1;
            /// <summary>
            /// Regular operator
            /// </summary>
            public const byte OPERATOR = 2;
            /// <summary>
            /// Merchant business developer
            /// </summary>
            public const byte Expand = 3;
            /// <summary>
            /// Store manager
            /// </summary>
            public const byte DIRECTOR = 11;
            /// <summary>
            /// Store clerk
            /// </summary>
            public const byte CLERK = 12;
        }

        /// <summary>
        /// Password type
        /// </summary>
        public interface PASSWORD_TYPE
        {
            /// <summary>
            /// Custom
            /// </summary>
            public const string CUSTOM = "custom";
            /// <summary>
            /// Default
            /// </summary>
            public const string DEFAULT = "default";
        }

        /// <summary>
        /// Default password
        /// </summary>
        public const string DEFAULT_PWD = "agpay666";

        /// <summary>
        /// Default payment password
        /// </summary>
        public const string DEFAULT_SIPW = "888666";

        /// <summary>
        /// Style code
        /// </summary>
        public interface STYLE_CODE
        {
            /// <summary>
            /// Style A
            /// </summary>
            public const string A = "shellA";
            /// <summary>
            /// Style B
            /// </summary>
            public const string B = "shellB";
        }

        /// <summary>
        /// Allowed image file formats for upload; must match WebSecurityConfig
        /// </summary>
        public static List<string> ALLOW_UPLOAD_IMG_SUFFIX => ["jpg", "png", "jpeg", "gif", "mp4"];

        /// <summary>
        /// Token validity period
        /// </summary>
        public const int TOKEN_TIME = 60 * 60 * 2; // unit: seconds, two hours

        /// <summary>
        /// access_token name
        /// </summary>
        public const string ACCESS_TOKEN_NAME = "authorization";

        /// <summary>
        /// QR code status: waiting-to be scanned, scanned-scanned, expired-expired, confirmed-confirmed, canceled-canceled
        /// </summary>
        public interface QR_CODE_STATUS
        {
            /// <summary>
            /// Waiting to be scanned
            /// </summary>
            public const string WAITING = "waiting";
            /// <summary>
            /// Scanned
            /// </summary>
            public const string SCANNED = "scanned";
            /// <summary>
            /// Expired
            /// </summary>
            public const string EXPIRED = "expired";
            /// <summary>
            /// Confirmed
            /// </summary>
            public const string CONFIRMED = "confirmed";
            /// <summary>
            /// Canceled
            /// </summary>
            public const string CANCELED = "canceled";
        }

        #region Cache keys
        /** !! Use different Redis databases for different systems !! **/
        /// <summary>
        /// Cache key: token set of the current user  example: TOKEN_1001_HcNheNDqHzhTIrT0lUXikm7xU5XY4Q
        /// </summary>
        public const string CACHE_KEY_TOKEN = "Token:TOKEN_{0}_{1}";
        /// <summary>
        /// Get token cache key
        /// </summary>
        /// <param name="sysUserId"></param>
        /// <param name="uuid"></param>
        /// <returns></returns>
        public static string GetCacheKeyToken(long sysUserId, string uuid) => string.Format(CACHE_KEY_TOKEN, sysUserId, arg1: uuid);

        /// <summary>
        /// Image captcha cache key
        /// </summary>
        private const string CACHE_KEY_IMG_CODE = "ImgCode:img_code_{0}";
        /// <summary>
        /// Get image captcha cache key
        /// </summary>
        /// <param name="imgToken"></param>
        /// <returns></returns>
        public static string GetCacheKeyImgCode(string imgToken) => string.Format(CACHE_KEY_IMG_CODE, imgToken);

        /// <summary>
        /// Login QR code content
        /// </summary>
        public static string LOGIN_QR_CODE_NO => $"AGPAY_LOGIN_QR_{Guid.NewGuid():N}";
        /// <summary>
        /// Login QR code cache key
        /// </summary>
        private const string CACHE_KEY_LOGIN_QR = "LoginQR:login_qr_{0}";
        /// <summary>
        /// Get login QR code cache key
        /// </summary>
        /// <param name="qrcodeNo"></param>
        /// <returns></returns>
        public static string GetCacheKeyLoginQR(string qrcodeNo) => string.Format(CACHE_KEY_LOGIN_QR, qrcodeNo);

        /// <summary>
        /// SMS verification code cache key
        /// </summary>
        private const string CACHE_KEY_SMS_CODE = "SmsCode:sms_code_{0}";
        /// <summary>
        /// Get SMS verification code cache key
        /// </summary>
        /// <param name="smsToken"></param>
        /// <returns></returns>
        public static string GetCacheKeySmsCode(string smsToken) => string.Format(CACHE_KEY_SMS_CODE, smsToken);

        /// <summary>
        /// Task distributed lock cache key
        /// </summary>
        private const string CACHE_KEY_TAKE_LOCK = "TaskLock:Task_{0}";
        /// <summary>
        /// Task distributed lock cache key
        /// </summary>
        /// <param name="taskName"></param>
        /// <returns></returns>
        public static string GetCacheKeyTaskLock(string taskName) => string.Format(CACHE_KEY_TAKE_LOCK, taskName);
        #endregion

        /// <summary>
        /// Login authentication type
        /// </summary>
        public interface AUTH_TYPE
        {
            /// <summary>
            /// Login username
            /// </summary>
            public const byte LOGIN_USER_NAME = 1;  //Login username
            /// <summary>
            /// Mobile phone number
            /// </summary>
            public const byte TELPHONE = 2;         //Mobile phone number
            /// <summary>
            /// Email
            /// </summary>
            public const byte EMAIL = 3;            //Email

            /// <summary>
            /// WeChat unionId
            /// </summary>
            public const byte WX_UNION_ID = 10;     //WeChat unionId
            /// <summary>
            /// WeChat Mini Program
            /// </summary>
            public const byte WX_MINI = 11;         //WeChat Mini Program
            /// <summary>
            /// WeChat Official Account
            /// </summary>
            public const byte WX_MP = 12;           //WeChat Official Account

            /// <summary>
            /// QQ
            /// </summary>
            public const byte QQ = 20;              //QQ
        }

        /// <summary>
        /// Menu type
        /// </summary>
        public interface ENT_TYPE
        {
            /// <summary>
            /// Left-side display menu
            /// </summary>
            public const string MENU_LEFT = "ML";   //Left-side display menu
            /// <summary>
            /// Other menus
            /// </summary>
            public const string MENU_OTHER = "MO";  //Other menus
            /// <summary>
            /// Page or button
            /// </summary>
            public const string PAGE_OR_BTN = "PB"; //Page or button
        }

        /// <summary>
        /// Channel interface type
        /// </summary>
        public interface IF_CODE
        {
            /// <summary>
            /// Alipay official payment
            /// </summary>
            public const string ALIPAY = "alipay";   // Alipay official payment
            /// <summary>
            /// WeChat Pay official payment
            /// </summary>
            public const string WXPAY = "wxpay";     // WeChat Pay official payment
            /// <summary>
            /// UnionPay QuickPass open platform
            /// </summary>
            public const string YSFPAY = "ysfpay";   // UnionPay QuickPass open platform
            /// <summary>
            /// Xiaoxin Pay
            /// </summary>
            public const string XXPAY = "xxpay";     // Xiaoxin Pay
            /// <summary>
            /// PayPal payment
            /// </summary>
            public const string PPPAY = "pppay";     // PayPal payment
            /// <summary>
            /// Suixingpay payment
            /// </summary>
            public const string SXFPAY = "sxfpay";   // Suixingpay payment
            /// <summary>
            /// Leshua Pay
            /// </summary>
            public const string LESPAY = "lespay";   // Leshua Pay
            /// <summary>
            /// Haike Rongtong Pay
            /// </summary>
            public const string HKRTPAY = "hkrtpay"; // Haike Rongtong Pay
            /// <summary>
            /// China UMS Pay
            /// </summary>
            public const string UMSPAY = "umspay";   // China UMS Pay
            /// <summary>
            /// Lichu Saobei Pay
            /// </summary>
            public const string LCSWPAY = "lcswpay"; // Lichu Saobei Pay
            /// <summary>
            /// Dougong Pay
            /// </summary>
            public const string DGPAY = "dgpay";     // Dougong Pay
            /// <summary>
            /// Lakala Pay
            /// </summary>
            public const string LKLPAY = "lklpay";   // Lakala Pay
            /// <summary>
            /// Yinsheng Pay
            /// </summary>
            public const string YSEPAY = "ysepay";   // Yinsheng Pay
            /// <summary>
            /// Allinpay
            /// </summary>
            public const string ALLINPAY = "allinpay";   // Allinpay
            /// <summary>
            /// Jialian Pay
            /// </summary>
            public const string JLPAY = "jlpay";   // Jialian Pay
        }

        /// <summary>
        /// Payment way codes
        /// </summary>
        public interface PAY_WAY_CODE
        {
            #region Special payment ways
            /// <summary>
            /// Redirect to the cashier via QR code to complete payment; user ID acquisition is integrated.
            /// </summary>
            public const string QR_CASHIER = "QR_CASHIER";  // Aggregated QR code payment ( Redirect to the cashier via QR code to complete payment; user ID acquisition is integrated.)
            /// <summary>
            /// Aggregated barcode payment (auto-detect barcode type) 
            /// </summary>
            public const string AUTO_BAR = "AUTO_BAR";      // Aggregated barcode payment (auto-detect barcode type) 
            #endregion

            /// <summary>
            /// Alipay barcode payment
            /// </summary>
            public const string ALI_BAR = "ALI_BAR";        //Alipay barcode payment
            /// <summary>
            /// Alipay service window payment
            /// </summary>
            public const string ALI_JSAPI = "ALI_JSAPI";    //Alipay service window payment
            /// <summary>
            /// Alipay app payment
            /// </summary>
            public const string ALI_APP = "ALI_APP";        //Alipay app payment
            /// <summary>
            /// Alipay desktop website payment
            /// </summary>
            public const string ALI_PC = "ALI_PC";          //Alipay desktop website payment
            /// <summary>
            /// Alipay WAP payment
            /// </summary>
            public const string ALI_WAP = "ALI_WAP";        //Alipay WAP payment
            /// <summary>
            /// Alipay QR code payment
            /// </summary>
            public const string ALI_QR = "ALI_QR";          //Alipay QR code payment
            /// <summary>
            /// Alipay Mini Program
            /// </summary>
            public const string ALI_LITE = "ALI_LITE";      //Alipay Mini Program
            /// <summary>
            /// Alipay order code payment
            /// </summary>
            public const string ALI_OC = "ALI_OC";          //Alipay order code payment

            /// <summary>
            /// UnionPay app payment
            /// </summary>
            public const string UP_APP = "UP_APP";          //UnionPay app payment
            /// <summary>
            /// UnionPay corporate online banking payment
            /// </summary>
            public const string UP_B2B = "UP_B2B";          //UnionPay corporate online banking payment
            /// <summary>
            /// UnionPay QR code (passive scan)
            /// </summary>
            public const string UP_BAR = "UP_BAR";          //UnionPay QR code (passive scan)
            /// <summary>
            /// UnionPay JS payment
            /// </summary>
            public const string UP_JSAPI = "UP_JSAPI";      //UnionPay JS payment
            /// <summary>
            /// UnionPay gateway payment
            /// </summary>
            public const string UP_PC = "UP_PC";            //UnionPay gateway payment
            /// <summary>
            /// UnionPay QR code (active scan)
            /// </summary>
            public const string UP_QR = "UP_QR";            //UnionPay QR code (active scan)
            /// <summary>
            /// UnionPay mobile website payment
            /// </summary>
            public const string UP_WAP = "UP_WAP";          //UnionPay mobile website payment

            /// <summary>
            /// QuickPass barcode payment
            /// </summary>
            public const string YSF_BAR = "YSF_BAR";        //QuickPass barcode payment
            /// <summary>
            /// QuickPass service window payment
            /// </summary>
            public const string YSF_JSAPI = "YSF_JSAPI";    //QuickPass service window payment

            /// <summary>
            /// e-CNY barcode
            /// </summary>
            public const string DCEP_BAR = "DCEP_BAR";      // e-CNY barcode
            /// <summary>
            /// e-CNY QR code
            /// </summary>
            public const string DCEP_QR = "DCEP_QR";        // e-CNY QR code

            /// <summary>
            /// WeChat app payment
            /// </summary>
            public const string WX_APP = "WX_APP";          //WeChat app payment
            /// <summary>
            /// WeChat JSAPI payment
            /// </summary>
            public const string WX_JSAPI = "WX_JSAPI";      //WeChat JSAPI payment
            /// <summary>
            /// WeChat Mini Program payment
            /// </summary>
            public const string WX_LITE = "WX_LITE";        //WeChat Mini Program payment
            /// <summary>
            /// WeChat barcode payment
            /// </summary>
            public const string WX_BAR = "WX_BAR";          //WeChat barcode payment
            /// <summary>
            /// WeChat H5 payment
            /// </summary>
            public const string WX_H5 = "WX_H5";            //WeChat H5 payment
            /// <summary>
            /// WeChat Native scan payment
            /// </summary>
            public const string WX_NATIVE = "WX_NATIVE";    //WeChat Native scan payment

            /// <summary>
            /// PayPal payment
            /// </summary>
            public const string PP_PC = "PP_PC";            // PayPal payment
        }

        /// <summary>
        /// Payment data package type
        /// </summary>
        public interface PAY_DATA_TYPE
        {
            /// <summary>
            /// Redirect URL mode  redirectUrl
            /// </summary>
            public const string PAY_URL = "payurl";             //Redirect URL mode  redirectUrl
            /// <summary>
            /// Form submission
            /// </summary>
            public const string FORM = "form";                  //Form submission
            /// <summary>
            /// WeChat app parameters
            /// </summary>
            public const string WX_APP = "wxapp";               //WeChat app parameters
            /// <summary>
            /// Alipay app parameters
            /// </summary>
            public const string ALI_APP = "aliapp";             //Alipay app parameters
            /// <summary>
            /// QuickPass app parameters
            /// </summary>
            public const string YSF_APP = "ysfapp";             //QuickPass app parameters
            /// <summary>
            /// QR code URL
            /// </summary>
            public const string CODE_URL = "codeUrl";           //QR code URL
            /// <summary>
            /// QR code image display URL
            /// </summary>
            public const string CODE_IMG_URL = "codeImgUrl";    //QR code image display URL
            /// <summary>
            /// No parameters
            /// </summary>
            public const string NONE = "none";                  //No parameters
            //public const string QR_CONTENT = "qrContent";       //Actual QR code content
        }

        /// <summary>
        /// Interface version
        /// </summary>
        public interface PAY_IF_VERSION
        {
            /// <summary>
            /// WeChat interface version V2
            /// </summary>
            public const string WX_V2 = "V2";  //WeChat interface version V2
            /// <summary>
            /// WeChat interface version V3
            /// </summary>
            public const string WX_V3 = "V3";  //WeChat interface version V3
        }

        public interface TOKEN_DATA_TYPE
        {
            public const byte PAY_ORDER_ID = 1;  //Pay order ID
            public const byte QRC_ID = 2;  //QR code plate ID
        }
        public static string GenTokenData(byte type, string id) => $"{{type: {type}, id: '{id}'}}";
    }



}
