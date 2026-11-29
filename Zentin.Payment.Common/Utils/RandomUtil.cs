using System.Text;

namespace Zentin.Payment.Common.Utils
{
    public class RandomUtil
    {
        /// <summary>
        /// Digits used for random selection
        /// </summary>
        public const string BASE_NUMBER = "0123456789";

        /// <summary>
        /// Characters used for random selection
        /// </summary>
        public const string BASE_CHAR = "abcdefghijklmnopqrstuvwxyz";

        /// <summary>
        /// Characters and digits used for random selection
        /// </summary>
        public const string BASE_CHAR_NUMBER = "abcdefghijklmnopqrstuvwxyz0123456789";

        /// <summary>
        /// Get a random string (digits and letters only)
        /// </summary>
        /// <param name="length">the length of the string</param>
        /// <returns>the random string</returns>
        public static string RandomString(int length)
        {
            return RandomString(BASE_CHAR_NUMBER, length);
        }

        /// <summary>
        /// Get a random string (digits and uppercase letters only)
        /// </summary>
        /// <param name="length">the length of the string</param>
        /// <returns>the random string</returns>
        public static string RandomStringUpper(int length)
        {
            return RandomString(BASE_CHAR_NUMBER, length).ToUpper();
        }

        /// <summary>
        /// Get a string containing digits only
        /// </summary>
        /// <param name="length">the length of the string</param>
        /// <returns>the random string</returns>
        public static string RandomNumbers(int length)
        {
            return RandomString(BASE_NUMBER, length);
        }

        /// <summary>
        /// Get a random string
        /// </summary>
        /// <param name="baseString">the sample to pick random characters from</param>
        /// <param name="length">the length of the string</param>
        /// <returns>the random string</returns>
        public static string RandomString(string baseString, int length)
        {
            if (string.IsNullOrWhiteSpace(baseString))
            {
                return "";
            }
            else
            {
                StringBuilder sb = new StringBuilder(length);
                if (length < 1)
                {
                    length = 1;
                }

                int baseLength = baseString.Length;

                for (int i = 0; i < length; ++i)
                {
                    int number = Random.Shared.Next(baseLength);
                    sb.Append(baseString[number]);
                }

                return sb.ToString();
            }
        }

        /// <summary>
        /// Get a random string via LINQ
        /// </summary>
        /// <param name="baseString">the sample to pick random characters from</param>
        /// <param name="length">the length of the string</param>
        /// <returns>the random string</returns>
        public static string RandomStringByLinq(string baseString, int length)
        {
            if (string.IsNullOrWhiteSpace(baseString))
                return "";
            if (length < 1)
                length = 1;
            return new string(Enumerable.Repeat(baseString, length).Select(chars => chars[Random.Shared.Next(baseString.Length)]).ToArray());
        }
    }
}
