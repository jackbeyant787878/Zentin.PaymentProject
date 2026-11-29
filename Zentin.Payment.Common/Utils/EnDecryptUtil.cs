using System.Security.Cryptography;
using System.Text;

namespace Zentin.Payment.Common.Utils
{
    /// <summary>
    /// Security helper class providing SHA-1 and other algorithms
    /// </summary>
    public class EnDecryptUtil
    {
        #region AES
        /// <summary>
        /// AES encryption
        /// </summary>
        /// <param name="plainText">the plaintext</param>
        /// <param name="key">the key</param>
        /// <returns></returns>
        public static string AESEncryptToHex(string plainText, string key)
        {
            byte[] plainBytes = Encoding.UTF8.GetBytes(plainText);
            byte[] cipherBytes = AESEncrypt(plainBytes, key);
            return StringUtil.ToHex(cipherBytes);
        }

        /// <summary>
        /// AES decryption
        /// </summary>
        /// <param name="cipherText">the ciphertext to decrypt</param>
        /// <param name="key">the key</param>
        /// <returns></returns>
        public static string AESDecryptFromHex(string cipherText, string key)
        {
            byte[] cipherBytes = StringUtil.UnHex(cipherText);
            byte[] plainBytes = AESDecrypt(cipherBytes, key);
            return Encoding.UTF8.GetString(plainBytes);
        }

        /// <summary>
        /// AES encryption
        /// </summary>
        /// <param name="plainBytes">the plaintext</param>
        /// <param name="key">the key</param>
        /// <returns></returns>
        private static byte[] AESEncrypt(byte[] plainBytes, string key)
        {
            var aes = Aes.Create();
            aes.Mode = CipherMode.ECB;
            aes.Padding = PaddingMode.PKCS7;
            aes.KeySize = 128;
            aes.Key = Encoding.UTF8.GetBytes(key);
            using (MemoryStream mStream = new MemoryStream())
            {
                using (CryptoStream cryptoStream = new CryptoStream(mStream, aes.CreateEncryptor(), CryptoStreamMode.Write))
                {
                    cryptoStream.Write(plainBytes, 0, plainBytes.Length);
                    cryptoStream.FlushFinalBlock();
                    return mStream.ToArray();
                }
            }
        }

        /// <summary>
        /// AES decryption
        /// </summary>
        /// <param name="cipherBytes">the ciphertext to decrypt</param>
        /// <param name="key">the key</param>
        /// <returns></returns>
        private static byte[] AESDecrypt(byte[] cipherBytes, string key)
        {
            var aes = Aes.Create();
            aes.Mode = CipherMode.ECB;
            aes.Padding = PaddingMode.PKCS7;
            aes.KeySize = 128;
            aes.Key = Encoding.UTF8.GetBytes(key);
            using (MemoryStream mStream = new MemoryStream(cipherBytes))
            {
                using (CryptoStream cryptoStream = new CryptoStream(mStream, aes.CreateDecryptor(), CryptoStreamMode.Read))
                {
                    using (StreamReader reader = new StreamReader(cryptoStream, Encoding.UTF8))
                    {
                        return Encoding.UTF8.GetBytes(reader.ReadToEnd());
                    }
                }
            }
        }
        #endregion

        #region SHA
        /// <summary>
        /// HMAC SHA256 hashing
        /// </summary>
        /// <param name="message">the original message to hash. When used for mini program SessionKey signing, message is the data packet of this POST request (usually JSON). In particular, for GET requests, message is a zero-length string.</param>
        /// <param name="secret">the secret key (e.g. the mini program SessionKey)</param>
        /// <returns></returns>
        public static string GetHmaConstantsha256(string message, string secret)
        {
            string str;
            message ??= "";
            secret ??= "";
            byte[] bytes = Encoding.UTF8.GetBytes(secret);
            byte[] numArray = Encoding.UTF8.GetBytes(message);
            using (HMACSHA256 hMAConstantsHA256 = new HMACSHA256(bytes))
            {
                byte[] numArray1 = hMAConstantsHA256.ComputeHash(numArray);
                StringBuilder stringBuilder = new StringBuilder();
                byte[] numArray2 = numArray1;
                for (int i = 0; i < (int)numArray2.Length; i++)
                {
                    stringBuilder.AppendFormat("{0:x2}", numArray2[i]);
                }
                str = stringBuilder.ToString();
            }
            return str;
        }

        /// <summary>
        /// Hash a string with the SHA-1 algorithm (lowercase)
        /// </summary>
        /// <param name="encypStr">the string to encrypt</param>
        /// <returns></returns>
        public static string GetSha1(string encypStr)
        {
            byte[] numArray = SHA1.HashData(Encoding.UTF8.GetBytes(encypStr));
            StringBuilder stringBuilder = new StringBuilder();
            byte[] numArray1 = numArray;
            for (int i = 0; i < (int)numArray1.Length; i++)
            {
                stringBuilder.AppendFormat("{0:x2}", numArray1[i]);
            }
            return stringBuilder.ToString();
        }
        #endregion

        #region MD5
        /// <summary>
        /// Get the lowercase MD5 signature result
        /// </summary>
        /// <param name="encypStr">the string to encrypt</param>
        /// <param name="encoding">the encoding</param>
        /// <returns></returns>
        public static string GetLowerMD5(string encypStr, Encoding encoding)
        {
            return EnDecryptUtil.GetMD5(encypStr, encoding).ToLower();
        }

        /// <summary>
        /// Get the uppercase MD5 signature result
        /// </summary>
        /// <param name="encypStr">the string to encrypt</param>
        /// <param name="encoding">the encoding</param>
        /// <returns></returns>
        public static string GetMD5(string encypStr, Encoding encoding)
        {
            byte[] bytes;
            try
            {
                bytes = encoding.GetBytes(encypStr);
            }
            catch
            {
                bytes = Encoding.GetEncoding("utf-8").GetBytes(encypStr);
            }
            return BitConverter.ToString(MD5.HashData(bytes)).Replace("-", "").ToUpper();
        }

        /// <summary>
        /// Get the uppercase MD5 signature result
        /// </summary>
        /// <param name="encypStr">the string to encrypt</param>
        /// <param name="charset">the encoding</param>
        /// <returns></returns>
        public static string GetMD5(string encypStr, string charset = "utf-8")
        {
            string mD5;
            charset ??= "utf-8";
            try
            {
                mD5 = EnDecryptUtil.GetMD5(encypStr, Encoding.GetEncoding(charset));
            }
            catch
            {
                mD5 = EnDecryptUtil.GetMD5("utf-8", Encoding.GetEncoding(charset));
            }
            return mD5;
        }
        #endregion
    }
}
