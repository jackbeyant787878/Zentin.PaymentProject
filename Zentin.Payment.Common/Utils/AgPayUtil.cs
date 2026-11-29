using Newtonsoft.Json.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using Zentin.Payment.Common.Constant;
using Zentin.Payment.Common.Exceptions;
namespace Zentin.Payment.Common.Utils
{
    public class AgPayUtil
    {
        public static string AES_KEY = "4ChT08phkz59hquD795X7w==";

        public static string RSA2_PRIVATE_KEY = "MIIEvQIBADANBgkqhkiG9w0BAQEFAASCBKcwggSjAgEAAoIBAQCE0MMXRT5Umh7aIpl5NdfyD2KUOFmopU+M1lv7kgW1iiABBxXxBkwtZybKUP/pFbgNCrXXxmZ9JNlWfQFjAn3GyE5BMKegRHoBxKuSs2EZSqJcLq0EGStECTaZkVkbCBbwG4iFH+rhi+kwAhNI+4eztmj38bE3T03VziMCPxoWvFvAUMC+mgn4uL7bmQTBXbPaQTnDw8zUGdqJPI3I7e/jA5/f1nn8O8G1NbLRnXvyMtKPNqtG4qZWU+eT+irjVdjNgwfl5c9e5zx/Ug3nLBGogHjiCKmv32kW1vUPZ8Phqwq6BfY1YXRn8iqzA/mt92xqwbEd2be2rjyOSCl2Rvy7AgMBAAECggEAaqoiVBkHMvjH2FY7PY5RjJRwjisnTnrdBXXOT575OM/iXhDrvTNakIgsLgWZUP9hXhAA9HbhLpYeeghQycxhaPjLaC2EIgF8ntjtFhc73w0CkdfmmckA51Yi5HhHwJ7hlRn3rTpx74vmzeiMxmtDk7/mU2Jm+c2V7CTuFsrI0AJyC09RVYryZLCJ1sFb58DmlGujOO+kT8RQMBeP9bSm7S8MhZoM8lq/uqHE/eclPZL4WzVsc/C2nU/DFPdHbK3S27CnZ0PnHr7l4GoFbfM0MnTnfOklLf7+jn1fNV2yCDb4ATbt1N2UFC9gXfAxL5GAx95cuwajmE0SCaSGsxHbiQKBgQDN90vUkT/ydbNcelEM42Wz0D78PaR2dQLmL891umfnBaN/ZcfKx5rcH57gwA+NYO/7UtvwjmgAOLOo7RLzD3DAnN5LnKK3N2jc2nOimJx1z3+HMDougsPlVwXCbdsj/dXEotNCCjgRqJMrtYdd8U3PaAeHzNEIyNJJ82vzRVVrDQKBgQClFFlcblnugF2d/rk9WgwHJ0OMmk7haHMXShT0n0TyuGkDu6dQlja6VnueaThZ98ac78JgDS19mrzHdZYwYZ8475nybSGyeNFD95MVXgjjfT8OVXt+Ts7x52FXCdOF847YCjJ/0J5mpQfwmfCqHaAS1ghL6U4lZNEB1wdD1hf05wKBgQCG5JHLdB23hBKmXI28rSmsrJSzywNteZEehO2QozbtfSnphBVn33ay+BqsA92rsHM73LajRAElM/2mgy5H9jLYU2TbjIidCjMpggD92omONwnE1nckgwwdpfLlteEyH0rj7+gAdoTmO8u3crpncmSNlApqjF/TKwNe34gx2ZTp+QKBgFfKU5+xXAhXofHVNmQnUEA5pFXQ9mQvrQ1Uq4JQdVVztv1yPY/A4wgD2CgtovdNqwVpCIEWYPvsX7rfkOjX8dpQqhlf6kzErd2sez8gzC9XO0J/OXa5qJrDR2QHaMNS/MNt4N9Sbfr+hxNweqmtqaR6yNy+DX4beH+3ADkWUZU/AoGAcZ09kFZjwBGxwzIdcY7AiiP42/5gqGbSQ5g4NF7pwBEYAN766D3xC0CPo8cZ/nA9+VIUwiqqSItUwI39QeeuNlcZf9G+7stosP2Gkc436Q6+0ElCMNwllNrVP7WkskqLMQ+oDheP91jEVT7Apj1HBwi8+2668F78B881sk40wfI=";

        private static readonly string encodingCharset = "utf-8";

        public static string AesEncode(string data) => EnDecryptUtil.AESEncryptToHex(data, AES_KEY);

        public static string AesDecode(string data) => EnDecryptUtil.AESDecryptFromHex(data, AES_KEY);

        /// <summary>
        /// Validate whether the WeChat/Alipay QR code conforms to the spec, and return the corresponding payment way code by payment type
        /// </summary>
        /// <param name="barCode">the barcode</param>
        /// <returns></returns>
        /// <exception cref="BizException"></exception>
        public static string GetPayWayCodeByBarCode(string barCode)
        {
            if (string.IsNullOrWhiteSpace(barCode))
            {
                throw new BizException("Barcode is empty");
            }
            // WeChat: user payment barcode rule: 18 digits, starting with 10, 11, 12, 13, 14, 15
            // Doc:https://pay.weixin.qq.com/wiki/doc/api/micropay.php?chapter=5_1
            if (barCode.Length == 18 && new Regex(@"^(10|11|12|13|14|15|16|17|18|19)(.*)").Match(barCode).Success)
            {
                return Constants.PAY_WAY_CODE.WX_BAR;
            }
            // Alipay: 16-24 digits starting with 25-30
            // Doc:https://doConstants.open.alipay.com/api_1/alipay.trade.pay/
            else if (barCode.Length >= 16 && barCode.Length <= 24 && new Regex(@"^(25|26|27|28|29|30)(.*)").Match(barCode).Success)
            {
                return Constants.PAY_WAY_CODE.ALI_BAR;
            }
            // QuickPass: QR code standard: 19 digits, starting with 62
            // Doc:https://wenku.baidu.com/view/b2eddcd09a89680203d8ce2f0066f5335a8167fa.html
            else if (barCode.Length == 19 && new Regex(@"^(62)(.*)").Match(barCode).Success)
            {
                return Constants.PAY_WAY_CODE.YSF_BAR;
            }
            else
            {
                // Unsupported barcode type for now
                throw new BizException("Unsupported barcode");
            }
        }

        public static string Sign(JObject param, string signType, string key)
        {
            if ("MD5".Equals(signType))
            {
                return GetSign(param, key);
            }
            else if ("RSA2".Equals(signType))
            {
                var signString = ConvertSignStringIncludeEmpty(param);
                return RsaUtil.Sign(signString, RSA2_PRIVATE_KEY, signType: "RSA2");
            }
            else
            {
                throw new BizException("Please set a correct signature type");
            }
        }

        public static string GetSign(JObject param, string key)
        {
            var map = param.ToObject<Dictionary<string, object>>();
            return GetSign(map, key);
        }

        /// <summary>
        /// Compute the signature digest
        /// </summary>
        /// <param name="param"></param>
        /// <param name="key">the merchant secret key</param>
        /// <returns></returns>
        public static string GetSign(Dictionary<string, object> map, string key)
        {
            var result = GetStrSort(map);
            result += $"key={key}";
            result = Md5(result, encodingCharset).ToUpper();
            return result;
        }

        public static bool Verify(JObject param, string signType, string sign, string appSecret, string appPublicKey)
        {
            if ("MD5".Equals(signType))
            {
                return VerifyMD5(param, sign, appSecret);
            }
            else if ("RSA2".Equals(signType))
            {
                return VerifyRSA2(param, sign, appPublicKey);
            }
            else
            {
                throw new BizException("Please set a correct signature type");
            }
        }

        private static bool VerifyMD5(JObject param, string sign, string key)
        {
            return sign.Equals(GetSign(param, key), StringComparison.OrdinalIgnoreCase);
        }

        private static bool VerifyRSA2(JObject param, string sign, string publicKey)
        {
            var signString = ConvertSignStringIncludeEmpty(param);
            var flag = RsaUtil.Verify(signString, publicKey, sign, signType: "RSA2");
            return flag;
        }

        /// <summary>
        /// Convert JSON data into key1=value1&key2=value2 form, ignoring null/empty values and the sign field*
        /// </summary>
        /// <param name="jobjParams"></param>
        /// <returns></returns>
        private static string ConvertSignStringIncludeEmpty(JObject jobjParams)
        {
            var keyValuePairs = jobjParams.ToObject<SortedDictionary<string, object>>();
            // Sort all parameters and join them as key=value&
            var keyvalues = keyValuePairs.Where(w => !w.Key.Equals("sign") && !string.IsNullOrEmpty(w.Value.ToString()))
                .OrderBy(o => o.Key)
                .Select(s => $"{s.Key}={s.Value}");
            return string.Join("&", keyvalues).Replace("\\", string.Empty).Replace(" ", string.Empty).Replace("\r", string.Empty).Replace("\n", string.Empty);
        }

        private static string GetStrSort(Dictionary<string, object> map)
        {
            var _map = new Dictionary<string, string>();
            foreach (var item in map)
            {
                if (item.Value == null || "".Equals(item.Value) || "".Equals(item.Value.ToString()) || "sign".Equals(item.Key))
                {
                    continue;
                }
                var value = item.Value.ToString();
                _map.Add(item.Key, value);
            }
            var values = _map.OrderBy(o => o.Key)
                .Select(s => $"{s.Key}={s.Value}");
            return string.Join("&", values);
        }

        /// <summary>
        /// Custom MD5-based string encryption method.
        /// </summary>
        /// <param name="str">the string to encrypt</param>
        /// <returns>the encrypted hexadecimal hash digest (string)</returns>
        private static string Md5(string str, string charset)
        {
            var buffer = Encoding.GetEncoding(charset).GetBytes(str);
            var digestData = MD5.HashData(buffer);
            return ToHex(digestData);
        }

        private static string ToHex(byte[] bytes, bool isUpper = false)
        {
            string hexString = string.Empty;
            if (bytes != null)
            {
                StringBuilder output = new StringBuilder();

                for (int i = 0; i < bytes.Length; i++)
                {
                    output.Append(bytes[i].ToString(isUpper ? "X2" : "x2"));
                }
                hexString = output.ToString();
            }
            return hexString;
        }
    }
}
