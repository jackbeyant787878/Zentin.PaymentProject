namespace Zentin.Payment.Application.YsePay
{
    /// <summary>
    /// Ysepay common configuration
    /// </summary>
    public class YsePayConfig
    {
        /// <summary>
        /// Gateway URL
        /// </summary>
        public const string QRCODE_GATEWAY = "https://openapi.ysepay.com/gateway.do";
        public const string OPENAPI_GATEWAY = "https://qrcode.ysepay.com/gateway.do";
        public const string SEARCH_GATEWAY = "https://search.ysepay.com/gateway.do";
    }
}
