using System.Security.Cryptography;
using System.Text;
using Newtonsoft.Json.Linq;
using Zentin.Payment.Domain.Entities.Order;

namespace Zentin.Payment.Application.Services
{
    /// <summary>
    /// Builds the signed merchant notify body (POST_JSON default).
    /// Ported from donor QueryPayOrderRS.BuildByPayOrder + PayMchNotifyService.GenNotifyUrlAndBody + AgPayUtil.GetSign.
    /// </summary>
    public static class MchNotifyPayloadBuilder
    {
        public static string BuildSignedJsonBody(PayOrder order, string appSecret)
        {
            var json = new JObject
            {
                ["PayOrderId"] = order.PayOrderId,
                ["MchNo"] = order.MchNo,
                ["AppId"] = order.AppId,
                ["MchOrderNo"] = order.MchOrderNo,
                ["IfCode"] = order.IfCode,
                ["WayCode"] = order.WayCode,
                ["Amount"] = order.Amount,
                ["Currency"] = order.Currency,
                ["State"] = (byte)order.State,
                ["ClientIp"] = order.ClientIp,
                ["Subject"] = order.Subject,
                ["Body"] = order.Body,
                ["ChannelOrderNo"] = order.ChannelOrderNo,
                ["ErrCode"] = order.ErrCode,
                ["ErrMsg"] = order.ErrMsg,
                ["ExtParam"] = order.ExtParam,
                ["SuccessTime"] = ToUnixSeconds(order.SuccessTime),
                ["CreatedAt"] = ToUnixSeconds(order.CreatedOnUtc),
                ["reqTime"] = DateTimeOffset.UtcNow.ToUnixTimeSeconds()
            };
            json["sign"] = GetSign(json, appSecret);
            return json.ToString(Newtonsoft.Json.Formatting.None);
        }

        // Donor QueryRefundOrderRS.cs:9-85 field set + PayMchNotifyService.RefundOrderNotifyAsync:116-146
        public static string BuildSignedJsonBody(RefundOrder refund, string appSecret)
        {
            var json = new JObject
            {
                ["RefundOrderId"] = refund.RefundOrderId,
                ["PayOrderId"] = refund.PayOrderId,
                ["MchNo"] = refund.MchNo,
                ["AppId"] = refund.AppId,
                ["MchRefundNo"] = refund.MchRefundNo,
                ["PayAmount"] = refund.PayAmount,
                ["RefundAmount"] = refund.RefundAmount,
                ["Currency"] = refund.Currency,
                ["State"] = (byte)refund.State,
                ["ChannelOrderNo"] = refund.ChannelOrderNo,
                ["ErrCode"] = refund.ErrCode,
                ["ErrMsg"] = refund.ErrMsg,
                ["ExtParam"] = refund.ExtParam,
                ["SuccessTime"] = ToUnixSeconds(refund.SuccessTime),
                ["CreatedAt"] = ToUnixSeconds(refund.CreatedOnUtc),
                ["reqTime"] = DateTimeOffset.UtcNow.ToUnixTimeSeconds()
            };
            json["sign"] = GetSign(json, appSecret);
            return json.ToString(Newtonsoft.Json.Formatting.None);
        }

        private static long? ToUnixSeconds(DateTime? value)
        {
            if (value == null) return null;
            // DateTime values loaded by EF have Kind Unspecified; must explicitly mark UTC before converting to epoch
            return new DateTimeOffset(DateTime.SpecifyKind(value.Value, DateTimeKind.Utc)).ToUnixTimeSeconds();
        }

        // Donor AgPayUtil.GetStrSort/GetSign ported as-is:
        // skip null/empty/sign, sort with the default string comparer, join with "&" then append "key={secret}" directly (no "&" separator), MD5 uppercase
        private static string GetSign(JObject json, string appSecret)
        {
            var sorted = json.Properties()
                .Where(p => !string.IsNullOrEmpty(p.Value.ToString()) && p.Name != "sign")
                .OrderBy(p => p.Name)
                .Select(p => $"{p.Name}={p.Value}");
            var source = string.Join("&", sorted) + $"key={appSecret}";
            return Convert.ToHexString(MD5.HashData(Encoding.UTF8.GetBytes(source)));
        }
    }
}