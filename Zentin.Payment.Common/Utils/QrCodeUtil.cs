using SkiaSharp;
using SkiaSharp.QrCode;
using SkiaSharp.QrCode.Models;
using System.Runtime.InteropServices;
using Zentin.Payment.Common.Response;


namespace Zentin.Payment.Common.Utils
{
    public static class ColorAdjuster
    {
        public static SKColor LightenColor(SKColor color, float hueShift)
        {
            // Convert the given color to the HSL color model
            ColorToHSL(color, out float hue, out float saturation, out float lightness);

            // Decrease the hue
            hue -= hueShift;
            if (hue < 0)
            {
                hue += 360;
            }

            // Increase the lightness
            lightness = Math.Min(lightness + 0.45f, lightness < 0.9f ? 0.9f : (lightness + (1f - lightness) / 2f));

            // Convert the HSL color model back to the RGB color model
            SKColor newColor = HSLToColor(hue, saturation, lightness);

            return newColor;
        }

        public static SKBitmap ChangeColor(string imgPath, string originColor, string targetColor)
        {
            using (var originalBitmap = QrCodeBuilder.GetSKBitmapAsync(imgPath).Result)
            {
                // Create a new bitmap object as the updated image
                SKBitmap updatedBitmap = new SKBitmap(originalBitmap.Width, originalBitmap.Height);

                var oldColor = SKColor.Parse(originColor);
                var newColor = SKColor.Parse(targetColor);
                // Iterate over every pixel of the image
                for (int x = 0; x < originalBitmap.Width; x++)
                {
                    for (int y = 0; y < originalBitmap.Height; y++)
                    {
                        // Get the color of the current pixel
                        SKColor pixelColor = originalBitmap.GetPixel(x, y);

                        // Check whether it matches the old color
                        if (pixelColor == oldColor)
                        {
                            // Replace with the new color
                            updatedBitmap.SetPixel(x, y, newColor);
                        }
                        else
                        {
                            // Keep the original color
                            updatedBitmap.SetPixel(x, y, pixelColor);
                        }
                    }
                }

                return updatedBitmap;
            }
        }

        // Convert the RGB color model to the HSL color model
        public static void ColorToHSL(SKColor color, out float hue, out float saturation, out float lightness)
        {
            float r = color.Red / 255f;
            float g = color.Green / 255f;
            float b = color.Blue / 255f;

            // Find the max and min among the RGB components
            float max = Math.Max(r, Math.Max(g, b));
            float min = Math.Min(r, Math.Min(g, b));

            // Compute the lightness
            hue = 0;
            saturation = 0;
            lightness = (max + min) / 2;

            // If max equals min, the color is gray
            if (max == min)
            {
                hue = 0;
                saturation = 0;
            }
            else
            {
                // Compute the saturation
                float d = max - min;
                saturation = lightness > 0.5f ? d / (2 - max - min) : d / (max + min);

                // Compute the hue
                switch (max)
                {
                    case var _ when max == r:
                        hue = (g - b) / d + (g < b ? 6 : 0);
                        break;

                    case var _ when max == g:
                        hue = (b - r) / d + 2;
                        break;

                    case var _ when max == b:
                        hue = (r - g) / d + 4;
                        break;
                }
                hue /= 6;
            }
        }

        // Convert the HSL color model to the RGB color model
        public static SKColor HSLToColor(float hue, float saturation, float lightness)
        {
            float r, g, b;

            // If saturation is 0, the color is gray
            if (saturation == 0)
            {
                r = g = b = lightness;
            }
            else
            {
                float q = lightness < 0.5f ? lightness * (1 + saturation) : lightness + saturation - lightness * saturation;
                float p = 2 * lightness - q;
                r = HueToRGB(p, q, hue + 1f / 3f);
                g = HueToRGB(p, q, hue);
                b = HueToRGB(p, q, hue - 1f / 3f);
            }

            return new SKColor((byte)(r * 255), (byte)(g * 255), (byte)(b * 255));
        }

        // Helper that converts a hue value to a value in the RGB color model
        private static float HueToRGB(float p, float q, float t)
        {
            if (t < 0) t += 1;
            if (t > 1) t -= 1;
            if (t < 1f / 6f) return p + (q - p) * 6f * t;
            if (t < 1f / 2f) return q;
            if (t < 2f / 3f) return p + (q - p) * (2f / 3f - t) * 6f;
            return p;
        }
    }

    public static class QrCodeBuilder
    {
        public static byte[] Generate(string content)
        {
            int width = 1080, height = 1080;
            return GenerateQrCode(content, SKColors.Black, ECCLevel.Q, width, height);
        }

        public static byte[] Generate(string content = "https://www.example.com", string iconPath = null)
        {
            int width = 1080, height = 1080, iconSizePercent = 16;
            int iconWidth = width / 100 * iconSizePercent;
            int iconHeight = height / 100 * iconSizePercent;

            if (string.IsNullOrWhiteSpace(iconPath))
            {
                return GenerateQrCode(content, SKColors.Black, ECCLevel.Q, width, height);
            }
            else
            {
                using (var image = GetSKBitmapAsync(iconPath).Result)
                {
                    using (var bitmap = new SKBitmap(iconWidth, iconHeight))
                    {
                        using (var canvas = new SKCanvas(bitmap))
                        {
                            canvas.Clear(SKColors.Transparent);

                            // Create a rounded-rectangle path
                            var path = new SKPath();
                            var rect = new SKRect(0, 0, iconWidth, iconHeight);
                            float cornerRadius = iconWidth * 0.1f;
                            path.AddRoundRect(rect, cornerRadius, cornerRadius);

                            // Draw the image within the clipped region
                            canvas.ClipPath(path);
                            canvas.DrawBitmap(image, rect);
                        }

                        var icon = new IconData
                        {
                            Icon = bitmap,
                            IconSizePercent = iconSizePercent,
                        };

                        return GenerateQrCode(content, SKColors.Black, icon, ECCLevel.Q, width, height);
                    }
                }
            }
        }

        public static byte[] GenerateQrCode(string content, SKColor? codeColor, ECCLevel eccLevel = ECCLevel.L, int width = 512, int height = 512, bool useRect = false)
        {
            // Generate QrCode
            using var generator = new QRCodeGenerator();
            var qr = generator.CreateQrCode(content, eccLevel);

            // Render to canvas
            var info = new SKImageInfo(width, height);
            using var surface = SKSurface.Create(info);
            var canvas = surface.Canvas;
            if (!codeColor.HasValue)
            {
                canvas.Render(qr, info.Width, info.Height);
            }
            else
            {
                if (useRect)
                {
                    canvas.Render(qr, new SKRect(0, 0, info.Width, info.Height), SKColor.Empty, codeColor.Value);
                }
                else
                {
                    canvas.Render(qr, info.Width, info.Height, SKColor.Empty, codeColor.Value);
                }
            }

            using var image = surface.Snapshot();
            using var data = image.Encode(SKEncodedImageFormat.Png, 100);

            return data.ToArray();
        }

        public static byte[] GenerateQrCode(string content, SKColor codeColor, SKColor backgroundColor, ECCLevel eccLevel = ECCLevel.L, int width = 512, int height = 512, bool useRect = false)
        {
            // Generate QrCode
            using var generator = new QRCodeGenerator();
            var qr = generator.CreateQrCode(content, eccLevel);

            // Render to canvas
            var info = new SKImageInfo(width, height);
            using var surface = SKSurface.Create(info);
            var canvas = surface.Canvas;
            if (useRect)
            {
                canvas.Render(qr, new SKRect(0, 0, info.Width, info.Height), SKColor.Empty, codeColor, backgroundColor);
            }
            else
            {
                canvas.Render(qr, info.Width, info.Height, SKColor.Empty, codeColor, backgroundColor);
            }

            using var image = surface.Snapshot();
            using var data = image.Encode(SKEncodedImageFormat.Png, 100);

            return data.ToArray();
        }

        public static byte[] GenerateQrCode(string content, SKColor? codeColor, IconData iconData, ECCLevel eccLevel = ECCLevel.L, int width = 512, int height = 512, bool useRect = false)
        {
            // Generate QrCode
            using var generator = new QRCodeGenerator();
            var qr = generator.CreateQrCode(content, eccLevel);

            // Render to canvas
            var info = new SKImageInfo(width, height);
            using var surface = SKSurface.Create(info);
            var canvas = surface.Canvas;
            if (useRect)
            {
                canvas.Render(qr, new SKRect(0, 0, info.Width, info.Height), SKColor.Empty, codeColor.Value, iconData);
            }
            else
            {
                canvas.Render(qr, info.Width, info.Height, SKColor.Empty, codeColor.Value, iconData);
            }

            using var image = surface.Snapshot();
            using var data = image.Encode(SKEncodedImageFormat.Png, 100);

            return data.ToArray();
        }

        public static byte[] GenerateQrCode(string content, SKColor codeColor, SKColor backgroundColor, IconData iconData, ECCLevel eccLevel = ECCLevel.L, int width = 512, int height = 512, bool useRect = false)
        {
            // Generate QrCode
            using var generator = new QRCodeGenerator();
            var qr = generator.CreateQrCode(content, eccLevel);

            // Render to canvas
            var info = new SKImageInfo(width, height);
            using var surface = SKSurface.Create(info);
            var canvas = surface.Canvas;
            if (useRect)
            {
                canvas.Render(qr, new SKRect(0, 0, info.Width, info.Height), SKColor.Empty, codeColor, backgroundColor, iconData);
            }
            else
            {
                canvas.Render(qr, info.Width, info.Height, SKColor.Empty, codeColor, backgroundColor, iconData);
            }

            using var image = surface.Snapshot();
            using var data = image.Encode(SKEncodedImageFormat.Png, 100);

            return data.ToArray();
        }

        public static async Task<SKBitmap> GetSKBitmapAsync(string path)
        {
            bool isUrl = Uri.TryCreate(path, UriKind.Absolute, out Uri uriResult)
                         && (uriResult.Scheme == Uri.UriSchemeHttp || uriResult.Scheme == Uri.UriSchemeHttps);

            SKBitmap bitmap;

            if (isUrl)
            {
                // logoPath is a URL
                // Use an HttpClient to fetch the image stream
                using (HttpClient client = new HttpClient())
                using (HttpResponseMessage response = await client.GetAsync(path))
                using (Stream stream = await response.Content.ReadAsStreamAsync())
                {
                    bitmap = SKBitmap.Decode(stream);
                }
            }
            else
            {
                // logoPath is not a URL
                // Use Image.FromFile to load the image from a file on disk
                bitmap = SKBitmap.Decode(path);
            }

            // Use the image object (logo) here
            return bitmap;
        }
    }

    public static class DrawQrCode
    {
        public static byte[] GenerateNoStyleImage(int width = 595, int cornerRadius = 50, string content = "https://www.example.com", string text = "No.220101000001")
        {
            using (var bitmap = new SKBitmap(width, width))
            {
                using (var canvas = new SKCanvas(bitmap))
                {
                    // Clear the canvas and draw the background color
                    canvas.Clear(SKColors.White);

                    // Get the full path of the font file
                    string fontFilePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "fonts", "arial.ttf");
                    // Load the font file
                    SKTypeface typeface = SKTypeface.FromFile(fontFilePath);
                    if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
                    {
                        typeface = SKTypeface.FromFamilyName("Arial");
                    }

                    int leftMargin = (int)(width * 0.05);
                    int topMargin = (int)(width * 0.05);
                    int middleWidth = width - (leftMargin * 2);
                    int middleLeft = leftMargin;
                    int middleTop = topMargin;
                    int middleRight = middleLeft + middleWidth;

                    // Draw the QR code
                    var qrCodeByte = QrCodeBuilder.Generate(content);
                    using (var stream = new MemoryStream(qrCodeByte))
                    using (var qrCodeImage = SKBitmap.Decode(stream))
                    {
                        using (var qrCodeSkBitmap = new SKBitmap(middleWidth, middleWidth))
                        {
                            using (var qrCodeCanvas = new SKCanvas(qrCodeSkBitmap))
                            {
                                qrCodeCanvas.Clear(SKColors.Transparent);

                                // Create a rounded-rectangle path
                                var path = new SKPath();
                                var qrCodeRect = new SKRect(0, 0, middleWidth, middleWidth);
                                path.AddRoundRect(qrCodeRect, cornerRadius, cornerRadius);

                                // Draw the image within the clipped region
                                qrCodeCanvas.ClipPath(path);
                                qrCodeCanvas.DrawBitmap(qrCodeImage, qrCodeRect);
                            }

                            var qrCodeSkImage = SKImage.FromBitmap(qrCodeSkBitmap);
                            var rect = new SKRect(middleLeft, middleTop, middleRight, middleTop + middleWidth);
                            canvas.DrawImage(qrCodeSkImage, rect);
                        }
                    }

                    // Create a paint object
                    using (var paint = new SKPaint
                    {
                        TextSize = 24,
                        IsAntialias = true,
                        Color = SKColors.Black,
                        TextAlign = SKTextAlign.Center,
                        Typeface = typeface
                    })
                    {
                        // Draw text on the canvas
                        canvas.DrawText(text, width / 2, topMargin + middleWidth, paint);
                    }
                }
                // Save the drawn image to a memory stream
                using (var image = SKImage.FromBitmap(bitmap))
                using (var data = image.Encode(SKEncodedImageFormat.Jpeg, 100))
                {
                    return data.ToArray();
                }
            }
        }

        public static byte[] GenerateStyleAImage(int width = 1190, int height = 1684, string backgroundColor = "#ff0000", int cornerRadius = 50, string logoPath = null, string title = null, string content = "https://www.example.com", string iconPath = null, string text = "No.220101000001", List<QrCodePayType> payTypes = null)
        {
            using (var bitmap = new SKBitmap(width, height))
            {
                using (var canvas = new SKCanvas(bitmap))
                {
                    var bgColor = SKColor.Parse(backgroundColor);
                    // Clear the canvas and draw the background color
                    canvas.Clear(bgColor);

                    // Get the full path of the font file
                    string fontFilePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "fonts", "arial.ttf");
                    string simsunfontFilePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "fonts", "simsun.ttc");
                    // Load the font file
                    SKTypeface typeface = SKTypeface.FromFile(fontFilePath);
                    SKTypeface simsunTypeface = SKTypeface.FromFile(simsunfontFilePath);
                    if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
                    {
                        typeface = SKTypeface.FromFamilyName("Arial");
                        var fontManager = SKFontManager.Default;
                        //simsunTypeface = fontManager.MatchCharacter(null, SKFontStyle.Bold, null, '汉');
                        simsunTypeface = fontManager.MatchCharacter('汉');
                    }

                    int leftMargin = (int)(width * 0.1);
                    int topMargin = (int)(width * 0.3);
                    int bottomMargin = (int)(width * 0.1);

                    // Create the white rounded rectangle in the middle
                    int middleWidth = width - (leftMargin * 2);
                    int middleHeight = height - topMargin - bottomMargin;
                    int middleLeft = leftMargin;
                    int middleTop = topMargin;
                    int middleRight = middleLeft + middleWidth;
                    int middleBottom = middleTop + middleHeight;

                    using (var paint = new SKPaint { Color = SKColors.White, IsAntialias = true })
                    {
                        var rect = new SKRect(middleLeft, middleTop, middleRight, middleBottom - cornerRadius);
                        canvas.DrawRoundRect(rect, cornerRadius, cornerRadius, paint);
                    }

                    SKColor color = ColorAdjuster.LightenColor(bgColor, 0);
                    using (var paint = new SKPaint { Color = color, IsAntialias = true })
                    {
                        var rect = new SKRect(middleLeft, middleTop + middleWidth, middleRight, middleBottom);
                        canvas.DrawRoundRect(rect, cornerRadius, cornerRadius, paint);
                    }

                    using (var paint = new SKPaint { Color = color, IsAntialias = true })
                    {
                        var rect = new SKRect(middleLeft, middleTop + middleWidth, middleRight, middleBottom - cornerRadius);
                        canvas.DrawRoundRect(rect, 0, 0, paint);
                    }

                    if (string.IsNullOrWhiteSpace(logoPath) && !string.IsNullOrWhiteSpace(title))
                    {
                        // Create a paint object
                        using (var paint = new SKPaint
                        {
                            TextSize = 48,
                            IsAntialias = true,
                            Color = SKColors.White,
                            TextAlign = SKTextAlign.Center,
                            Typeface = simsunTypeface
                        })
                        {
                            // Draw text on the canvas
                            canvas.DrawText(title, width / 2, topMargin / 2, paint);
                        }
                    }

                    if (!string.IsNullOrWhiteSpace(logoPath))
                    {
                        // Draw the logo image on the canvas
                        using (var logoBitmap = QrCodeBuilder.GetSKBitmapAsync(logoPath).Result)
                        {
                            int logoX = (width - logoBitmap.Width) / 2;
                            int logoY = (topMargin - logoBitmap.Height) / 2;
                            canvas.DrawBitmap(logoBitmap, logoX, logoY);
                        }
                    }

                    // Draw the QR code
                    var qrCodeByte = QrCodeBuilder.Generate(content, iconPath);
                    using (var stream = new MemoryStream(qrCodeByte))
                    using (var qrCodeImage = SKBitmap.Decode(stream))
                    {
                        var qrCodeWidth = middleWidth - cornerRadius / 2;
                        var qrCodeLeft = middleLeft + cornerRadius / 2;
                        var qrCodeRight = middleRight - cornerRadius / 2;
                        var qrCodeTop = middleTop + cornerRadius / 2;
                        var qrCodeBottom = middleTop + qrCodeWidth;
                        using (var qrCodeSkBitmap = new SKBitmap(qrCodeWidth, qrCodeWidth))
                        {
                            using (var qrCodeCanvas = new SKCanvas(qrCodeSkBitmap))
                            {
                                qrCodeCanvas.Clear(SKColors.Transparent);

                                // Create a rounded-rectangle path
                                var path = new SKPath();
                                var qrCodeRect = new SKRect(0, 0, qrCodeWidth, qrCodeWidth);
                                path.AddRoundRect(qrCodeRect, cornerRadius, cornerRadius);

                                // Draw the image within the clipped region
                                qrCodeCanvas.ClipPath(path);
                                qrCodeCanvas.DrawBitmap(qrCodeImage, qrCodeRect);
                            }

                            var qrCodeSkImage = SKImage.FromBitmap(qrCodeSkBitmap);
                            var rect = new SKRect(qrCodeLeft, qrCodeTop, qrCodeRight, qrCodeBottom);
                            canvas.DrawImage(qrCodeSkImage, rect);
                        }
                    }

                    // Create a paint object
                    using (var paint = new SKPaint
                    {
                        TextSize = 48,
                        IsAntialias = true,
                        Color = SKColors.Black,
                        TextAlign = SKTextAlign.Center,
                        Typeface = typeface
                    })
                    {
                        // Draw text on the canvas
                        canvas.DrawText(text, width / 2, topMargin + middleWidth - cornerRadius / 2, paint);
                    }

                    payTypes = payTypes.Where(w => !string.IsNullOrWhiteSpace(w.ImgUrl)).ToList();
                    int payLogoWidth = (int)(width * 0.1);
                    int payTypeCount = payTypes.Count;
                    int payLogoPadding = ((width - leftMargin * 2) - (int)(payTypeCount * (width * 0.1))) / (payTypeCount + 1); // spacing between each logo
                    bool isExistAlias = payTypes.Any(a => !string.IsNullOrWhiteSpace(a.Alias));
                    int index = 0;
                    foreach (var item in payTypes)
                    {
                        int payLogoLeft = (leftMargin + payLogoPadding) + (payLogoWidth + payLogoPadding) * index;
                        int payLogoTop = (topMargin + middleWidth) + (height - (topMargin + middleWidth + bottomMargin) - payLogoWidth) / 2;

                        int payLogoRight = payLogoLeft + payLogoWidth;

                        int textHeight = 50;

                        int payLogoHeight = payLogoWidth + (isExistAlias ? textHeight : 0);
                        int payLogoBottom = payLogoTop + payLogoHeight;

                        string payLogoPath = item.ImgUrl;
                        using (var payLogoOriginImage = QrCodeBuilder.GetSKBitmapAsync(payLogoPath).Result)
                        {
                            using (var payLogoBitmap = new SKBitmap(payLogoWidth, payLogoHeight))
                            {
                                using (var pagLogoCanvas = new SKCanvas(payLogoBitmap))
                                {
                                    pagLogoCanvas.Clear(SKColors.Transparent);

                                    var pagLogoOriginRect = new SKRect(0, 0, payLogoWidth, payLogoWidth);
                                    pagLogoCanvas.DrawBitmap(payLogoOriginImage, pagLogoOriginRect);

                                    if (!string.IsNullOrWhiteSpace(item.Alias))
                                    {
                                        // Create a paint object
                                        using (var paint = new SKPaint
                                        {
                                            TextSize = 25,
                                            IsAntialias = true,
                                            Color = SKColors.White,
                                            TextAlign = SKTextAlign.Center,
                                            Typeface = simsunTypeface,
                                        })
                                        {
                                            // Draw text on the canvas
                                            pagLogoCanvas.DrawText(item.Alias, payLogoWidth / 2, payLogoWidth + (payLogoHeight - payLogoWidth) / 2, paint);
                                        }
                                    }
                                }

                                payLogoTop -= isExistAlias ? textHeight / 2 : 0;
                                payLogoBottom -= isExistAlias ? textHeight / 2 : 0;
                                var payLogoImage = SKImage.FromBitmap(payLogoBitmap);
                                var pagLogoRect = new SKRect(payLogoLeft, payLogoTop, payLogoRight, payLogoBottom);
                                canvas.DrawImage(payLogoImage, pagLogoRect);
                            }

                            //var payLogoImage = SKImage.FromBitmap(payLogoOriginImage);
                            //var pagLogoRect = new SKRect(payLogoLeft, payLogoTop, payLogoRight, payLogoBottom);
                            //canvas.DrawImage(payLogoImage, pagLogoRect);
                        }

                        index++;
                    }
                }

                // Save the drawn image to a memory stream
                using (var image = SKImage.FromBitmap(bitmap))
                using (var data = image.Encode(SKEncodedImageFormat.Jpeg, 100))
                {
                    return data.ToArray();
                }
            }
        }

        public static byte[] GenerateStyleBImage(int width = 1190, int height = 1684, string backgroundColor = "#ff0000", int cornerRadius = 50, string logoPath = null, string title = null, string content = "https://www.example.com", string iconPath = null, string text = "No.220101000001", List<QrCodePayType> payTypes = null)
        {
            using (var bitmap = new SKBitmap(width, height))
            {
                using (var canvas = new SKCanvas(bitmap))
                {
                    var bgColor = SKColor.Parse(backgroundColor);
                    // Clear the canvas and draw the background color
                    canvas.Clear(bgColor);

                    // Get the full path of the font file
                    string fontFilePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "fonts", "arial.ttf");
                    string simsunFontFilePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "fonts", "simsun.ttc");
                    // Load the font file
                    SKTypeface typeface = SKTypeface.FromFile(fontFilePath);
                    SKTypeface simsunTypeface = SKTypeface.FromFile(simsunFontFilePath);
                    if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
                    {
                        typeface = SKTypeface.FromFamilyName("Arial");
                        var fontManager = SKFontManager.Default;
                        //simsunTypeface = fontManager.MatchCharacter(null, SKFontStyle.Bold, null, '汉');
                        simsunTypeface = fontManager.MatchCharacter('汉');
                    }

                    int leftMargin = (int)(width * 0.1);
                    int topMargin = (int)(width * 0.1);
                    int bottomMargin = (int)(width * 0.1);

                    // Create the white rounded rectangle in the middle
                    int middleWidth = width - (leftMargin * 2);
                    int middleHeight = (int)((height - topMargin * 2) * 0.8);
                    int middleLeft = leftMargin;
                    int middleTop = topMargin;
                    int middleRight = middleLeft + middleWidth;
                    int middleBottom = middleTop + middleHeight;

                    using (var paint = new SKPaint { Color = SKColors.White, IsAntialias = true })
                    {
                        var rect = new SKRect(middleLeft, middleTop, middleRight, middleBottom);
                        canvas.DrawRoundRect(rect, cornerRadius, cornerRadius, paint);
                    }

                    SKColor color = ColorAdjuster.LightenColor(bgColor, 0);
                    var padding = leftMargin / 2;
                    var bottomHeight = height - (middleBottom + padding + bottomMargin);
                    using (var paint = new SKPaint { Color = color, IsAntialias = true })
                    {
                        var rect = new SKRect(middleLeft, middleBottom + padding, middleRight, middleBottom + padding + bottomHeight);
                        canvas.DrawRoundRect(rect, cornerRadius, cornerRadius, paint);
                    }

                    if (string.IsNullOrWhiteSpace(logoPath) && !string.IsNullOrWhiteSpace(title))
                    {
                        // Create a paint object
                        using (var paint = new SKPaint
                        {
                            TextSize = 48,
                            IsAntialias = true,
                            Color = bgColor,
                            TextAlign = SKTextAlign.Center,
                            Typeface = simsunTypeface
                        })
                        {
                            // Draw text on the canvas
                            canvas.DrawText(title, width / 2, middleTop + (middleHeight - middleWidth) / 2 + cornerRadius, paint);
                        }
                    }

                    if (!string.IsNullOrWhiteSpace(logoPath))
                    {
                        // Draw the logo image on the canvas
                        using (var logoBitmap = QrCodeBuilder.GetSKBitmapAsync(logoPath).Result)
                        {
                            int logoX = (width - logoBitmap.Width) / 2;
                            int logoY = middleTop + (middleHeight - middleWidth - logoBitmap.Height) / 2 + cornerRadius;
                            canvas.DrawBitmap(logoBitmap, logoX, logoY);
                        }
                    }

                    // Draw the QR code
                    var qrCodeByte = QrCodeBuilder.Generate(content, iconPath);
                    using (var stream = new MemoryStream(qrCodeByte))
                    using (var qrCodeImage = SKBitmap.Decode(stream))
                    {
                        var qrCodeWidth = middleWidth - cornerRadius / 2;
                        var qrCodeLeft = middleLeft + cornerRadius / 2;
                        var qrCodeRight = middleRight - cornerRadius / 2;
                        var qrCodeTop = middleBottom - middleWidth + cornerRadius / 2;
                        var qrCodeBottom = middleBottom - cornerRadius / 2;
                        using (var qrCodeSkBitmap = new SKBitmap(qrCodeWidth, qrCodeWidth))
                        {
                            using (var qrCodeCanvas = new SKCanvas(qrCodeSkBitmap))
                            {
                                qrCodeCanvas.Clear(SKColors.Transparent);

                                // Create a rounded-rectangle path
                                var path = new SKPath();
                                var qrCodeRect = new SKRect(0, 0, qrCodeWidth, qrCodeWidth);
                                path.AddRoundRect(qrCodeRect, cornerRadius, cornerRadius);

                                // Draw the image within the clipped region
                                qrCodeCanvas.ClipPath(path);
                                qrCodeCanvas.DrawBitmap(qrCodeImage, qrCodeRect);
                            }

                            var qrCodeSkImage = SKImage.FromBitmap(qrCodeSkBitmap);
                            var rect = new SKRect(qrCodeLeft, qrCodeTop, qrCodeRight, qrCodeBottom);
                            canvas.DrawImage(qrCodeSkImage, rect);
                        }
                    }

                    // Create a paint object
                    using (var paint = new SKPaint
                    {
                        TextSize = 48,
                        IsAntialias = true,
                        Color = SKColors.Black,
                        TextAlign = SKTextAlign.Center,
                        Typeface = typeface
                    })
                    {
                        // Draw text on the canvas
                        canvas.DrawText(text, width / 2, middleBottom - cornerRadius / 2, paint);
                    }

                    payTypes = payTypes.Where(w => !string.IsNullOrWhiteSpace(w.ImgUrl)).ToList();
                    int payLogoWidth = (int)(width * 0.1);
                    int payTypeCount = payTypes.Count;
                    int payLogoPadding = ((width - leftMargin * 2) - (int)(payTypeCount * (width * 0.1))) / (payTypeCount + 1); // spacing between each logo
                    bool isExistAlias = payTypes.Any(a => !string.IsNullOrWhiteSpace(a.Alias));
                    int index = 0;
                    foreach (var item in payTypes)
                    {
                        int textHeight = 50;
                        int payLogoHeight = payLogoWidth + (isExistAlias ? textHeight : 0);

                        int payLogoLeft = (leftMargin + payLogoPadding) + (payLogoWidth + payLogoPadding) * index;
                        int payLogoTop = middleBottom + padding + (bottomHeight - payLogoHeight) / 2;

                        int payLogoRight = payLogoLeft + payLogoWidth;

                        int payLogoBottom = payLogoTop + payLogoHeight;

                        string payLogoPath = item.ImgUrl;
                        using (var payLogoOriginImage = QrCodeBuilder.GetSKBitmapAsync(payLogoPath).Result)
                        {
                            using (var payLogoBitmap = new SKBitmap(payLogoWidth, payLogoHeight))
                            {
                                using (var pagLogoCanvas = new SKCanvas(payLogoBitmap))
                                {
                                    pagLogoCanvas.Clear(SKColors.Transparent);

                                    var pagLogoOriginRect = new SKRect(0, 0, payLogoWidth, payLogoWidth);
                                    pagLogoCanvas.DrawBitmap(payLogoOriginImage, pagLogoOriginRect);

                                    if (!string.IsNullOrWhiteSpace(item.Alias))
                                    {
                                        // Create a paint object
                                        using (var paint = new SKPaint
                                        {
                                            TextSize = 25,
                                            IsAntialias = true,
                                            Color = SKColors.White,
                                            TextAlign = SKTextAlign.Center,
                                            Typeface = simsunTypeface,
                                        })
                                        {
                                            // Draw text on the canvas
                                            pagLogoCanvas.DrawText(item.Alias, payLogoWidth / 2, payLogoWidth + (payLogoHeight - payLogoWidth) / 2, paint);
                                        }
                                    }
                                }

                                payLogoTop += isExistAlias ? textHeight / 4 : 0;
                                payLogoBottom += isExistAlias ? textHeight / 4 : 0;
                                var payLogoImage = SKImage.FromBitmap(payLogoBitmap);
                                var pagLogoRect = new SKRect(payLogoLeft, payLogoTop, payLogoRight, payLogoBottom);
                                canvas.DrawImage(payLogoImage, pagLogoRect);
                            }

                            //var payLogoImage = SKImage.FromBitmap(payLogoOriginImage);
                            //var pagLogoRect = new SKRect(payLogoLeft, payLogoTop, payLogoRight, payLogoBottom);
                            //canvas.DrawImage(payLogoImage, pagLogoRect);
                        }

                        index++;
                    }
                }

                // Save the drawn image to a memory stream
                using (var image = SKImage.FromBitmap(bitmap))
                using (var data = image.Encode(SKEncodedImageFormat.Jpeg, 100))
                {
                    return data.ToArray();
                }
            }
        }

        public static string BitmapToBase64String(byte[] inArray)
        {
            return Convert.ToBase64String(inArray);
        }

        public static string BitmapToImageBase64String(byte[] inArray)
        {
            return $"data:image/jpeg;base64,{Convert.ToBase64String(inArray)}";
        }
    }
}
