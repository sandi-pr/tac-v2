using MoltenCore.Data;
using QRCoder;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using SkiaSharp;
using System.Diagnostics;

//UPDATE: 4-6-2025, support cross-platform by Nur Cholis

namespace MoltenCore.Utility
{
    public static class QRCodes
    {
        public static SKBitmap GenerateQRCodeImage(string data, string lightColor = "#FFFFFF", string darkColor = "#000000", int pixelsPerModule = 10)
        {
            var qrGenerator = new QRCodeGenerator();
            var qrCodeData = qrGenerator.CreateQrCode(data, QRCodeGenerator.ECCLevel.Q);
            var matrix = qrCodeData.ModuleMatrix;
            int size = matrix.Count * pixelsPerModule;

            var bitmap = new SKBitmap(size, size);
            using var canvas = new SKCanvas(bitmap);
            canvas.Clear(SKColor.Parse(lightColor));
            var paint = new SKPaint
            {
                Color = SKColor.Parse(darkColor),
                Style = SKPaintStyle.Fill
            };

            for (int y = 0; y < matrix.Count; y++)
            {
                for (int x = 0; x < matrix.Count; x++)
                {
                    if (matrix[y][x])
                    {
                        canvas.DrawRect(x * pixelsPerModule, y * pixelsPerModule, pixelsPerModule, pixelsPerModule, paint);
                    }
                }
            }

            return bitmap;
        }

        public static byte[] GenerateQRCodeBytes(string data, string lightColor = "#FFFFFF", string darkColor = "#000000", int pixelsPerModule = 10)
        {
            using var bitmap = GenerateQRCodeImage(data, lightColor, darkColor, pixelsPerModule);
            using var image = SKImage.FromBitmap(bitmap);
            using var dataStream = image.Encode(SKEncodedImageFormat.Png, 100);
            return dataStream.ToArray();
        }

        public static string GenerateQRCodeBase64DataUrl(string data, string lightColor = "#FFFFFF", string darkColor = "#000000", int pixelsPerModule = 10)
        {
            var bytes = GenerateQRCodeBytes(data, lightColor, darkColor, pixelsPerModule);
            return "data:image/png;base64," + Convert.ToBase64String(bytes);
        }

        public static string GenerateQRCodeUrl(string data, string lightColor = "#FFFFFF", string darkColor = "#000000")
        {
            return Settings.Current().Platform.RootUrl + "/core/view/qr/code?value=" + Uri.EscapeDataString(data) +
                   "&lightcolor=" + Uri.EscapeDataString(lightColor) + "&darkColor=" + Uri.EscapeDataString(darkColor);
        }
    }
}