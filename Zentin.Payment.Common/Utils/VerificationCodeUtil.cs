using System.Runtime.InteropServices;
using SkiaSharp;

namespace Zentin.Payment.Common.Utils
{
    public class VerificationCodeUtil
    {
        /// <summary>
        ///  Generate a random verification code
        /// </summary>
        /// <param name="len"></param>
        /// <returns></returns>
        public static string GenerateValidateCode(int len)
        {
            // Character set to choose from  
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";

            // Create a new random number generator  
            Random random = new();

            // Generate the code  
            string code = new string(Enumerable.Repeat(chars, len)
                .Select(s => s[random.Next(s.Length)]).ToArray());
            return code;
        }

        public static string RandomVerificationCode(int lengths)
        {
            string[] chars = ["0", "1", "2", "3", "4", "5", "6", "7", "8", "9", "a", "b", "c", "d", "e", "f", "g", "h", "i", "j", "k", "l", "m", "n", "p", "q", "r", "s", "t", "u", "v", "w", "x", "y", "z", "A", "B", "C", "D", "E", "F", "G", "H", "I", "J", "K", "L", "M", "N", "P", "P", "Q", "R", "S", "T", "U", "V", "W", "X", "Y", "Z"];
            string code = "";
            Random random = new Random();
            for (int i = 0; i < lengths; i++)
            {
                code += chars[random.Next(chars.Length)];
            }
            return code;
        }

        public static SKBitmap DrawImage(string code, int? imageWidth = null, int imageHeight = 32, int fontSize = 15)
        {
            var width = imageWidth ?? code.Length * 18;
            var colors = new SKColor[] {
                SKColors.LightSalmon, SKColors.Aqua, SKColors.LightSkyBlue, SKColors.Aquamarine,
                SKColors.Lime, SKColors.MediumOrchid, SKColors.Chartreuse, SKColors.Chocolate,
                SKColors.MediumPurple, SKColors.MediumSeaGreen, SKColors.CornflowerBlue, SKColors.MediumTurquoise,
                SKColors.MediumSpringGreen, SKColors.OrangeRed, SKColors.DarkOrange, SKColors.Orchid,
                SKColors.DarkOrchid, SKColors.DarkViolet, SKColors.DeepPink, SKColors.DeepSkyBlue,
                SKColors.DodgerBlue, SKColors.ForestGreen, SKColors.Red, SKColors.Green,
                SKColors.GreenYellow, SKColors.HotPink, SKColors.SpringGreen, SKColors.LawnGreen,
                SKColors.Tomato, SKColors.Yellow, SKColors.YellowGreen, SKColors.Gold
            };

            var random = new Random();
            var fonts = new[] { "verdana.ttf", "micross.ttf", "comic.ttf", "arial.ttf", "simsun.ttc" };
            // Get the full path of the font file
            string fontFilePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "fonts", fonts[random.Next(fonts.Length)]);

            // Load the font file
            SKTypeface typeface = SKTypeface.FromFile(fontFilePath);
            if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
            {
                fonts = new[] { "Verdana", "Microsoft Sans Serif", "Comic Sans MS", "Arial", "宋体" };
                typeface = SKTypeface.FromFamilyName(fonts[random.Next(fonts.Length)], SKFontStyle.Bold);
            }

            // Create an SKBitmap object
            var bitmap = new SKBitmap(width, imageHeight);
            using (var canvas = new SKCanvas(bitmap))
            {
                // Fill the image background with white
                canvas.Clear(SKColors.White);

                // Draw verification code noise
                for (int i = 0; i < random.Next(60, 80); i++)
                {
                    int pointX = random.Next(width);
                    int pointY = random.Next(imageHeight);
                    canvas.DrawLine(pointX, pointY, pointX + 1, pointY, new SKPaint() { Color = SKColors.LightGray });
                }

                // Draw 1 random line
                canvas.DrawLine(
                    new SKPoint(random.Next(width), random.Next(imageHeight)),
                    new SKPoint(random.Next(width), random.Next(imageHeight)),
                    new SKPaint() { Color = colors[random.Next(colors.Length)], StrokeWidth = random.Next(3) });

                // Draw the verification code
                for (int i = 0; i < code.Length; i++)
                {
                    float x = (width - fontSize * code.Length) / 2 + fontSize * i + random.Next(fontSize / 2);
                    float y = (imageHeight + fontSize) / 2 + random.Next(-fontSize / 4, fontSize / 4);
                    canvas.DrawText(code.Substring(i, 1),
                        x,
                        y,
                        new SKPaint() { Color = colors[random.Next(colors.Length)], TextSize = fontSize, Typeface = typeface });
                }

                // Draw verification code noise
                for (int i = 0; i < random.Next(30, 50); i++)
                {
                    int pointX = random.Next(width);
                    int pointY = random.Next(imageHeight);
                    canvas.DrawLine(pointX, pointY, pointX, pointY + 1, new SKPaint() { Color = colors[random.Next(colors.Length)], StrokeWidth = 1 });
                }

                // Draw 1 random line
                canvas.DrawLine(
                    new SKPoint(random.Next(width), random.Next(imageHeight)),
                    new SKPoint(random.Next(width), random.Next(imageHeight)),
                    new SKPaint() { Color = colors[random.Next(colors.Length)], StrokeWidth = random.Next(3) });
            }
            return bitmap;
        }

        public static string BitmapToBase64String(SKBitmap bitmap)
        {
            using var image = SKImage.FromBitmap(bitmap);
            using var data = image.Encode(SKEncodedImageFormat.Jpeg, 100);
            return Convert.ToBase64String(data.ToArray());
        }

        public static string BitmapToImageBase64String(SKBitmap bitmap)
        {
            using var image = SKImage.FromBitmap(bitmap);
            using var data = image.Encode(SKEncodedImageFormat.Jpeg, 100);
            return $"data:image/jpeg;base64,{Convert.ToBase64String(data.ToArray())}";
        }
    }
}
