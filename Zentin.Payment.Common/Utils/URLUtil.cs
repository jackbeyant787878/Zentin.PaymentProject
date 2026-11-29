using System.Text;
using System.Web;
using Newtonsoft.Json.Linq;

namespace Zentin.Payment.Common.Utils
{
    public class URLUtil
    {
        public static string EncodeAll(string url)
        {
            return HttpUtility.UrlEncode(url, Encoding.UTF8);
        }

        public static string DecodeAll(string url)
        {
            return HttpUtility.UrlDecode(url, Encoding.UTF8);
        }

        public static string AppendUrlQuery(string url, JObject param)
        {
            if (string.IsNullOrWhiteSpace(url) || param == null)
            {
                return url;
            }

            StringBuilder sb = new StringBuilder(url);
            if (url.IndexOf('?') < 0)
            {
                sb.Append('?');
            }

            // Whether the URL already has query conditions
            bool isHasCondition = url.Contains('=');

            foreach (var item in param)
            {
                if (item.Value != null)
                {
                    if (isHasCondition)
                    {
                        sb.Append('&'); // query conditions exist, so append &
                    }
                    else
                    {
                        isHasCondition = true; // change to: query conditions now exist
                    }
                    sb.Append(item.Key).Append('=').Append(HttpUtility.UrlEncode(item.Value.ToString(), Encoding.UTF8));
                }
            }

            return sb.ToString();
        }
    }
}
