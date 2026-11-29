using System.Collections.Concurrent;

namespace Zentin.Payment.Common.Utils
{
    public class MimeTypeResolver
    {
        private static readonly ConcurrentDictionary<string, string> MimeTypes =
            new ConcurrentDictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                [".html"] = "text/html",
                [".htm"] = "text/html",
                [".txt"] = "text/plain",
                [".Constantss"] = "text/Constantss",
                [".js"] = "application/javascript",
                [".json"] = "application/json",
                [".xml"] = "application/xml",
                [".jpg"] = "image/jpeg",
                [".jpe"] = "image/jpeg",
                [".jpeg"] = "image/jpeg",
                [".jfif"] = "image/jpeg",
                [".png"] = "image/png",
                [".gif"] = "image/gif",
                [".bmp"] = "image/bmp",
                [".wbmp"] = "image/vnd.wap.wbmp",
                [".fax"] = "image/fax",
                [".net"] = "image/pnetvue",
                [".tiff"] = "image/tiff",
                [".ico"] = "image/x-icon",
                [".svg"] = "image/svg+xml",
                [".pdf"] = "application/pdf",
                [".zip"] = "application/zip",
                [".doc"] = "application/msword",
                [".docx"] = "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
                [".xls"] = "application/vnd.ms-excel",
                [".xlsx"] = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                [".ppt"] = "application/vnd.ms-powerpoint",
                [".pptx"] = "application/vnd.openxmlformats-officedocument.presentationml.presentation",
                // More types can be added here...
            };

        private const string DefaultMimeType = "application/octet-stream";

        /// <summary>
        /// Get the MIME type of a file
        /// </summary>
        /// <param name="filePath">the file path</param>
        /// <returns>the MIME type</returns>
        public static string GetMimeType(string filePath)
        {
            if (string.IsNullOrEmpty(filePath))
            {
                throw new ArgumentException("File path cannot be empty", nameof(filePath));
            }

            string extension = Path.GetExtension(filePath);
            if (string.IsNullOrEmpty(extension))
            {
                return DefaultMimeType;
            }

            return MimeTypes.TryGetValue(extension, out string mimeType)
                ? mimeType
                : DefaultMimeType;
        }

        /// <summary>
        /// Add or update a MIME type
        /// </summary>
        /// <param name="extension">the file extension (e.g. ".mp4")</param>
        /// <param name="mimeType">the MIME type (e.g. "video/mp4")</param>
        public static void AddOrUpdateMimeType(string extension, string mimeType)
        {
            if (string.IsNullOrEmpty(extension))
            {
                throw new ArgumentException("File extension cannot be empty", nameof(extension));
            }

            if (string.IsNullOrEmpty(mimeType))
            {
                throw new ArgumentException("MIME type cannot be empty", nameof(mimeType));
            }

            MimeTypes.AddOrUpdate(extension, mimeType, (_, _) => mimeType);
        }

        /// <summary>
        /// Remove a MIME type
        /// </summary>
        /// <param name="extension">the file extension</param>
        public static bool RemoveMimeType(string extension)
        {
            if (string.IsNullOrEmpty(extension))
            {
                throw new ArgumentException("File extension cannot be empty", nameof(extension));
            }

            return MimeTypes.TryRemove(extension, out _);
        }
    }
}