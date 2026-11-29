using System.Text;

namespace Zentin.Payment.Common.Utils
{
    public sealed class Base64Util
    {
        /// <summary>
        /// Base64 encode using UTF-8
        /// </summary>
        /// <param name="source">the plaintext to encode</param>
        /// <returns>the encoded string</returns>
        public static string EncodeBase64(string source) => EncodeBase64(Encoding.UTF8, source);

        /// <summary>
        /// Base64 encode
        /// </summary>
        /// <param name="codeName">the encoding used for encoding</param>
        /// <param name="source">the plaintext to encode</param>
        /// <returns></returns>
        public static string EncodeBase64(Encoding encode, string source)
        {
            string result;
            byte[] bytes = encode.GetBytes(source);
            try
            {
                result = Convert.ToBase64String(bytes);
            }
            catch
            {
                result = source;
            }
            return result;
        }

        /// <summary>
        /// Base64 decode using UTF-8
        /// </summary>
        /// <param name="result">the ciphertext to decode</param>
        /// <returns>the decoded string</returns>
        public static string DecodeBase64(string result) => DecodeBase64(Encoding.UTF8, result);

        /// <summary>
        /// Base64 decode
        /// </summary>
        /// <param name="codeName">the encoding used for decoding; must match the encoding used for encoding</param>
        /// <param name="result">the ciphertext to decode</param>
        /// <returns>the decoded string</returns>
        public static string DecodeBase64(Encoding encode, string result)
        {
            string decode;
            byte[] bytes = Convert.FromBase64String(result);
            try
            {
                decode = encode.GetString(bytes);
            }
            catch
            {
                decode = result;
            }
            return decode;
        }
    }
}
