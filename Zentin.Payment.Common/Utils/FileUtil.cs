using Zentin.Payment.Common.Constant;
using Zentin.Payment.Common.Exceptions;
namespace Zentin.Payment.Common.Utils
{
    /// <summary>
    /// File utility class
    /// </summary>
    public class FileUtil
    {
        /// <summary>
        /// Get the file extension
        /// </summary>
        /// <param name="fullFileName"></param>
        /// <param name="appendDot">whether to prepend the dot</param>
        /// <returns></returns>
        public static string GetFileSuffix(string fullFileName, bool appendDot)
        {
            if (fullFileName == null || fullFileName.IndexOf('.') < 0 || fullFileName.Length <= 1)
            {
                return "";
            }
            return string.Concat(appendDot ? "." : "", fullFileName.AsSpan(fullFileName.LastIndexOf('.') + 1));
        }


        /// <summary>
        /// Get a valid image format; returns null for unsupported image types
        /// </summary>
        /// <param name="filePath"></param>
        /// <returns></returns>
        /// <exception cref="BizException"></exception>
        public static string GetImgSuffix(string filePath)
        {
            string suffix = GetFileSuffix(filePath, false).ToLower();
            if (Constants.ALLOW_UPLOAD_IMG_SUFFIX.Contains(suffix))
            {
                return suffix;
            }
            throw new BizException("Unsupported image type");
        }
    }
}
