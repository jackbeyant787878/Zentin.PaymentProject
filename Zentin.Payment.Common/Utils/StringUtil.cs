using System.Globalization;
using System.Text;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Zentin.Payment.Common.Utils
{
    public static class StringUtil
    {
        public static string ToHex(byte[] bytes, bool isUpper = false)
        {
            StringBuilder sb = new StringBuilder();
            foreach (byte b in bytes)
            {
                sb.Append(b.ToString(isUpper ? "X2" : "x2"));
            }
            return sb.ToString();
        }

        public static byte[] UnHex(string hex)
        {
            int len = hex.Length / 2;
            byte[] bytes = new byte[len];
            for (int i = 0; i < len; i++)
            {
                bytes[i] = Convert.ToByte(hex.Substring(i * 2, 2), 16);
            }
            return bytes;
        }

        //public static string ToHex(byte[] bytes) // 0xae00cf => "AE00CF "
        //{
        //    string hexString = string.Empty;
        //    if (bytes != null)
        //    {
        //        StringBuilder strB = new StringBuilder();

        //        for (int i = 0; i < bytes.Length; i++)
        //        {
        //            strB.Append(bytes[i].ToString("X2"));
        //        }
        //        hexString = strB.ToString().ToLower();
        //    }
        //    return hexString;
        //}

        //public static byte[] UnHex(string hex)
        //{
        //    byte[] inputByteArray = new byte[hex.Length / 2];
        //    for (int x = 0; x < hex.Length / 2; x++)
        //    {
        //        int i = (Convert.ToInt32(hex.Substring(x * 2, 2), 16));
        //        inputByteArray[x] = (byte)i;
        //    }
        //    return inputByteArray;
        //}

        public static string ToHex(string s) => ToHex(s, Encoding.UTF8.ToString(), false);

        /// Convert a string to its hexadecimal representation
        /// Encoding, e.g. "utf-8","gb2312"
        /// Whether to separate each character with a comma
        public static string ToHex(string s, string charset, bool fenge)
        {
            if ((s.Length % 2) != 0)
            {
                s += " ";// space
                         //throw new ArgumentException("s is not valid chinese string!");
            }
            System.Text.Encoding chs = System.Text.Encoding.GetEncoding(charset);
            byte[] bytes = chs.GetBytes(s);
            string str = "";
            for (int i = 0; i < bytes.Length; i++)
            {
                str += string.Format("{0:X}", bytes[i]);
                if (fenge && (i != bytes.Length - 1))
                {
                    str += string.Format("{0}", ",");
                }
            }
            return str.ToLower();
        }

        /// Convert hexadecimal to a string in the given encoding
        /// Encoding, e.g. "utf-8","gb2312"
        public static string UnHex(string hex, string charset)
        {
            ArgumentNullException.ThrowIfNull(hex);
            hex = hex.Replace(",", "");
            hex = hex.Replace("\n", "");
            hex = hex.Replace("\\", "");
            hex = hex.Replace(" ", "");
            if (hex.Length % 2 != 0)
            {
                //hex += "20";// space
                throw new ArgumentException("hex is not a valid number!", nameof(hex));
            }
            // Convert hex to a byte array.
            byte[] bytes = new byte[hex.Length / 2];
            for (int i = 0; i < bytes.Length; i++)
            {
                try
                {
                    // Every two characters form one byte.
                    bytes[i] = byte.Parse(hex.Substring(i * 2, 2), NumberStyles.HexNumber);
                }
                catch
                {
                    // Rethrow an exception with custom message.
                    throw new ArgumentException("hex is not a valid hex number!", nameof(hex));
                }
            }
            Encoding chs = Encoding.GetEncoding(charset);
            return chs.GetString(bytes);
        }

        /// <summary>
        /// Mask the string with asterisks: keep the first and last few characters, replace the rest with asterisks
        /// </summary>
        /// <param name="content">the input string</param>
        /// <param name="frontNum"></param>
        /// <param name="endNum"></param>
        /// <param name="starNum"></param>
        /// <returns></returns>
        public static string Str2Star(string content, int frontNum, int endNum, int starNum)
        {
            if (frontNum >= content.Length || frontNum < 0)
            {
                return content;
            }
            if (endNum >= content.Length || endNum < 0)
            {
                return content;
            }
            if (frontNum + endNum >= content.Length)
            {
                return content;
            }
            string starStr = "";
            for (int i = 0; i < starNum; i++)
            {
                starStr += "*";
            }
            return content.SubstringUp(0, frontNum) + starStr
                    + content.SubstringUp(content.Length - endNum, content.Length);
        }

        /// <summary>
        /// Merge two JSON strings
        /// If keys are the same, the latter value overwrites the former
        /// If keys differ, merge into the former
        /// </summary>
        /// <param name="originStr"></param>
        /// <param name="mergeStr"></param>
        /// <returns>the merged JSON string</returns>
        public static string Merge(string originStr, string mergeStr)
        {
            if (string.IsNullOrWhiteSpace(originStr) || string.IsNullOrWhiteSpace(mergeStr))
            {
                return null;
            }

            JObject originJSON = JObject.Parse(originStr);
            JObject mergeJSON = JObject.Parse(mergeStr);

            if (originJSON == null || mergeJSON == null)
            {
                return null;
            }

            originJSON.Merge(mergeJSON, new JsonMergeSettings() { MergeArrayHandling = MergeArrayHandling.Replace });
            //return originJSON.ToString();
            return JsonConvert.SerializeObject(originJSON, Formatting.None);// compact JSON
        }

        public static string SubstringUp(this string value, int beginIndex, int endIndex)
        {
            int length = value.Length;
            CheckBoundsBeginEnd(beginIndex, endIndex, length);
            //int subLen = endIndex - beginIndex;
            if (beginIndex == 0 && endIndex == length)
            {
                return value;
            }
            return value.Substring(beginIndex, endIndex - beginIndex);
        }

        public static void CheckBoundsBeginEnd(int begin, int end, int length)
        {
            if (begin < 0 || begin > end || end > length)
            {
                throw new ArgumentException($"begin {begin}, end {end}, length {length}");
            }
        }

        public static string GetUUID() => Guid.NewGuid().ToString("N") + Environment.CurrentManagedThreadId;

        public static string GetUUID(int endAt) => GetUUID().Substring(0, endAt);

        /// <summary>
        /// Whether the URL is an http or https link
        /// </summary>
        /// <param name="url"></param>
        /// <returns></returns>
        public static bool IsAvailableUrl(string url) => !string.IsNullOrWhiteSpace(url) && (url.StartsWith("http://") || url.StartsWith("https://"));

        /// <summary>
        /// Use the default value when the value is null
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="value"></param>
        /// <param name="defaultValue"></param>
        /// <returns></returns>
        public static T DefaultIfEmpty<T>(T value, T defaultValue) => value == null ? defaultValue : value;
        /// <summary>
        /// Use an empty string as the default when the value is null or whitespace
        /// </summary>
        /// <param name="str"></param>
        /// <returns></returns>
        public static string DefaultString(string str) => DefaultString(str, "");
        /// <summary>
        /// Use the default value when the value is null or whitespace
        /// </summary>
        /// <param name="str"></param>
        /// <param name="defaultStr"></param>
        /// <returns></returns>
        public static string DefaultString(string str, string defaultStr) => string.IsNullOrWhiteSpace(str) ? defaultStr : str;
        /// <summary>
        /// The first non-null, non-empty string
        /// </summary>
        /// <param name="strs"></param>
        /// <returns></returns>
        public static string FirstNonNullAndNonEmptyString(params string[] strs) => strs.FirstOrDefault(s => !string.IsNullOrEmpty(s));
        /// <summary>
        /// The first non-null, non-whitespace string
        /// </summary>
        /// <param name="strs"></param>
        /// <returns></returns>
        public static string FirstNonNullAndNonWhiteSpaceString(params string[] strs) => strs.FirstOrDefault(s => !string.IsNullOrWhiteSpace(s));
        /// <summary>
        /// Join non-null, non-empty strings
        /// </summary>
        /// <param name="separator"></param>
        /// <param name="strs"></param>
        /// <returns></returns>
        public static string JoinNonNullAndNonEmptyString(string separator, params string[] strs) => string.Join(separator, strs.Where(s => !string.IsNullOrEmpty(s)));
        /// <summary>
        /// Join non-null, non-whitespace strings
        /// </summary>
        /// <param name="separator"></param>
        /// <param name="strs"></param>
        /// <returns></returns>
        public static string JoinNonNullAndNonWhiteSpaceString(string separator, params string[] strs) => string.Join(separator, strs.Where(s => !string.IsNullOrWhiteSpace(s)));
        /// <summary>
        /// Whether any is null or empty
        /// </summary>
        /// <param name="strs"></param>
        /// <returns></returns>
        public static bool IsAnyNullOrEmpty(params string[] strs) => strs.Any(s => string.IsNullOrEmpty(s));
        /// <summary>
        /// Whether any is null or whitespace
        /// </summary>
        /// <param name="strs"></param>
        /// <returns></returns>
        public static bool IsAnyNullOrWhiteSpace(params string[] strs) => strs.Any(s => string.IsNullOrWhiteSpace(s));
        /// <summary>
        /// Whether all are null or empty
        /// </summary>
        /// <param name="strs"></param>
        /// <returns></returns>
        public static bool IsAllNullOrEmpty(params string[] strs) => !strs.Any(s => !string.IsNullOrEmpty(s));
        /// <summary>
        /// Whether all are null or whitespace
        /// </summary>
        /// <param name="strs"></param>
        /// <returns></returns>
        public static bool IsAllNullOrWhiteSpace(params string[] strs) => !strs.Any(s => !string.IsNullOrWhiteSpace(s));
        /// <summary>
        /// Whether all are non-null and non-empty
        /// </summary>
        /// <param name="strs"></param>
        /// <returns></returns>
        public static bool IsAllNotNullOrEmpty(params string[] strs) => !strs.Any(s => string.IsNullOrEmpty(s));
        /// <summary>
        /// Whether all are non-null and non-whitespace
        /// </summary>
        /// <param name="strs"></param>
        /// <returns></returns>
        public static bool IsAllNotNullOrWhiteSpace(params string[] strs) => !strs.Any(s => string.IsNullOrWhiteSpace(s));
    }
}
