using SkiaSharp;
using System;
using System.Threading.Tasks;

namespace lab2.Models;

public class ImageProcessor
{
    public void ApplySepia(SKBitmap bmp, bool useParallel)
    {
        if (bmp.ColorType != SKColorType.Bgra8888 || bmp.BytesPerPixel != 4)
        {
            throw new ArgumentException("Image must use BGRA8888 pixel format.", nameof(bmp));
        }

        if (useParallel)
            ApplyMultiThread(bmp);
        else
            ApplySingleThread(bmp);
    }

    private unsafe void ApplySingleThread(SKBitmap bmp)
    {
        byte* ptr = (byte*)bmp.GetPixels().ToPointer();

        for (int y = 0; y < bmp.Height; y++)
        {
            byte* row = ptr + y * bmp.RowBytes;

            for (int x = 0; x < bmp.Width; x++)
            {
                ProcessPixel(row + x * 4);
            }
        }
    }

    private unsafe void ApplyMultiThread(SKBitmap bmp)
    {
        byte* ptr = (byte*)bmp.GetPixels().ToPointer();

        Parallel.For(0, bmp.Height, y =>
        {
            byte* row = ptr + y * bmp.RowBytes;

            for (int x = 0; x < bmp.Width; x++)
            {
                ProcessPixel(row + x * 4);
            }
        });
    }

    private unsafe void ProcessPixel(byte* pixel)
    {
        // Достаем каналы (B, G, R в SKColorType.Bgra8888)
        byte b = pixel[0];
        byte g = pixel[1];
        byte r = pixel[2];

        // Применяем формулы сепии
        pixel[2] = (byte)Math.Min(255, 0.393 * r + 0.769 * g + 0.189 * b); // New R
        pixel[1] = (byte)Math.Min(255, 0.349 * r + 0.686 * g + 0.168 * b); // New G
        pixel[0] = (byte)Math.Min(255, 0.272 * r + 0.534 * g + 0.131 * b); // New B
    }
}
