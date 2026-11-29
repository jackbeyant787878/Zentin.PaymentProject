namespace Zentin.Payment.Common.Utils
{
    public class ImageValidator
    {
        private static readonly Dictionary<string, string> ImageExtensions =
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                { ".jpg", "image/jpeg" },
                { ".jpeg", "image/jpeg" },
                { ".jpe", "image/jpeg" },
                { ".jfif", "image/jpeg" },
                { ".png", "image/png" },
                { ".gif", "image/gif" },
                { ".bmp", "image/bmp" },
                { ".tiff", "image/tiff" },
                { ".tif", "image/tiff" },
                { ".ico", "image/x-icon" },
                { ".wbmp", "image/vnd.wap.wbmp" },
                { ".fax", "image/fax" },
                { ".net", "image/pnetvue" }
            };

        private static readonly Dictionary<ReadOnlyMemory<byte>, string> ImageSignatures =
            new Dictionary<ReadOnlyMemory<byte>, string>(new ByteArrayEqualityComparer())
            {
                { new byte[] { 0xFF, 0xD8, 0xFF }, "image/jpeg" }, // JPEG/JFIF/JPE
                { new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A }, "image/png" }, // PNG
                { new byte[] { 0x47, 0x49, 0x46, 0x38 }, "image/gif" }, // GIF (GIF87a or GIF89a)
                { new byte[] { 0x42, 0x4D }, "image/bmp" }, // BMP
                { new byte[] { 0x49, 0x49, 0x2A, 0x00 }, "image/tiff" }, // TIFF (little endian)
                { new byte[] { 0x4D, 0x4D, 0x00, 0x2A }, "image/tiff" }, // TIFF (big endian)
                { new byte[] { 0x00, 0x00, 0x01, 0x00 }, "image/x-icon" }, // ICO
                { new byte[] { 0x00, 0x00, 0x00, 0x0C, 0x66, 0x74, 0x79, 0x70, 0x77, 0x62, 0x6D, 0x70 }, "image/vnd.wap.wbmp" }, // WBMP
            };

        /// <summary>
        /// Verify whether the file is an image and return its MIME type
        /// </summary>
        /// <param name="filePath">the file path</param>
        /// <param name="mimeType">the output MIME type</param>
        /// <returns>whether it is an image</returns>
        public static bool IsImage(string filePath, out string mimeType)
        {
            mimeType = null;

            if (string.IsNullOrEmpty(filePath) || !File.Exists(filePath))
            {
                return false; // invalid file path or file does not exist
            }

            string extension = Path.GetExtension(filePath);
            if (string.IsNullOrEmpty(extension) || !ImageExtensions.TryGetValue(extension, out mimeType))
            {
                return false; // invalid extension
            }

            try
            {
                // Read the file header
                byte[] fileHeader = new byte[12]; // read the first 12 bytes to cover all known image file signatures
                using (FileStream fs = new FileStream(filePath, FileMode.Open, FileAccess.Read))
                {
                    int bytesRead = fs.Read(fileHeader, 0, fileHeader.Length);
                    if (bytesRead == 0)
                    {
                        return false; // file is empty
                    }

                    // Check the file signature
                    foreach (var signature in ImageSignatures)
                    {
                        if (fileHeader.AsSpan(0, signature.Key.Length).SequenceEqual(signature.Key.Span))
                        {
                            mimeType = signature.Value;
                            return true;
                        }
                    }
                }

                // If the file signature does not match but the extension is valid, still treat it as an image
                return true;
            }
            catch (Exception)
            {
                return false; // failed to read the file
            }
        }

        /// <summary>
        /// Custom comparer for byte arrays
        /// </summary>
        private class ByteArrayEqualityComparer : IEqualityComparer<ReadOnlyMemory<byte>>
        {
            public bool Equals(ReadOnlyMemory<byte> x, ReadOnlyMemory<byte> y)
            {
                return x.Span.SequenceEqual(y.Span);
            }

            public int GetHashCode(ReadOnlyMemory<byte> obj)
            {
                HashCode hashCode = new HashCode();
                foreach (byte b in obj.Span)
                {
                    hashCode.Add(b);
                }
                return hashCode.ToHashCode();
            }
        }
    }
}