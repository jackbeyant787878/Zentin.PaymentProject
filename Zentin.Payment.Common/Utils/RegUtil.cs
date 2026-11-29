using System.Text.RegularExpressions;

namespace Zentin.Payment.Common.Utils
{
    public sealed class RegUtil
    {
        public const string REG_EMAIL = @"^[a-zA-Z0-9_.+-]+@[a-zA-Z0-9-]+\.[a-zA-Z0-9-.]+$"; // check whether it is a mobile number
        public const string REG_MOBILE = "^1\\d{10}$"; // check whether it is a mobile number
        public const string REG_ALIPAY_USER_ID = "^2088\\d{12}$"; // check whether it is an Alipay user ID: 16 digits starting with 2088

        public static bool IsAliPayUserId(string aliPayUserId)
        {
            Regex regex = new Regex(REG_ALIPAY_USER_ID);
            return regex.IsMatch(aliPayUserId);
        }

        public static bool IsMobile(string mobile)
        {
            Regex regex = new Regex(REG_MOBILE);
            return regex.IsMatch(mobile);
        }

        public static bool IsEmail(string email)
        {
            Regex regex = new Regex(REG_EMAIL);
            return regex.IsMatch(email);
        }
    }
}
