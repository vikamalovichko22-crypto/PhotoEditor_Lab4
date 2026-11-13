using System.Drawing;
using System.Drawing.Drawing2D;
using PhotoEditor.Core.Interfaces;

namespace PhotoEditor.Core.Services;

public class ImageProcessor : IImageProcessor
{
   public Bitmap Crop(Bitmap source, Rectangle region)
   {
      if (source == null) throw new ArgumentNullException(nameof(source));
      var safe = Rectangle.Intersect(new Rectangle(0, 0, source.Width, source.Height), region);
      if (safe.Width <= 0 || safe.Height <= 0)
         throw new ArgumentException("Region outside image bounds", nameof(region));

      var result = new Bitmap(safe.Width, safe.Height);
      using var g = Graphics.FromImage(result);
      g.DrawImage(source, new Rectangle(0, 0, safe.Width, safe.Height), safe, GraphicsUnit.Pixel);
      return result;
   }

   public Bitmap Rotate(Bitmap source, float angle)
   {
      if (source == null) throw new ArgumentNullException(nameof(source));
      angle %= 360f;
      if (angle < 0) angle += 360f;

      if (Math.Abs(angle - 90f) < 0.001f) return Rotate90(source, true);
      if (Math.Abs(angle - 180f) < 0.001f) return Rotate180(source);
      if (Math.Abs(angle - 270f) < 0.001f) return Rotate90(source, false);

      double rad = angle * Math.PI / 180.0;
      double cos = Math.Abs(Math.Cos(rad));
      double sin = Math.Abs(Math.Sin(rad));
      int newW = (int)Math.Ceiling(source.Width * cos + source.Height * sin);
      int newH = (int)Math.Ceiling(source.Width * sin + source.Height * cos);

      var result = new Bitmap(newW, newH);
      using var g = Graphics.FromImage(result);
      g.InterpolationMode = InterpolationMode.HighQualityBicubic;
      g.TranslateTransform(newW / 2f, newH / 2f);
      g.RotateTransform(angle);
      g.TranslateTransform(-source.Width / 2f, -source.Height / 2f);
      g.DrawImage(source, 0, 0);
      return result;
   }

   private static Bitmap Rotate90(Bitmap src, bool clockwise)
   {
      var result = new Bitmap(src.Height, src.Width);
      using var g = Graphics.FromImage(result);
      if (clockwise)
      {
         g.TranslateTransform(result.Width, 0);
         g.RotateTransform(90);
      }
      else
      {
         g.TranslateTransform(0, result.Height);
         g.RotateTransform(-90);
      }
      g.DrawImage(src, 0, 0);
      return result;
   }

   private static Bitmap Rotate180(Bitmap src)
   {
      var result = new Bitmap(src.Width, src.Height);
      using var g = Graphics.FromImage(result);
      g.TranslateTransform(src.Width, src.Height);
      g.RotateTransform(180);
      g.DrawImage(src, 0, 0);
      return result;
   }

   public Bitmap ApplyBrightness(Bitmap source, float factor)
   {
      if (source == null) throw new ArgumentNullException(nameof(source));
      var result = new Bitmap(source.Width, source.Height);
      for (int y = 0; y < source.Height; y++)
         for (int x = 0; x < source.Width; x++)
         {
            var c = source.GetPixel(x, y);
            result.SetPixel(x, y, Color.FromArgb(
                c.A,
                Clamp((int)(c.R * factor)),
                Clamp((int)(c.G * factor)),
                Clamp((int)(c.B * factor))));
         }
      return result;
   }

   public Bitmap ApplyColorShift(Bitmap source, float r, float g, float b)
   {
      if (source == null) throw new ArgumentNullException(nameof(source));
      var result = new Bitmap(source.Width, source.Height);
      for (int y = 0; y < source.Height; y++)
         for (int x = 0; x < source.Width; x++)
         {
            var c = source.GetPixel(x, y);
            result.SetPixel(x, y, Color.FromArgb(
                c.A,
                Clamp((int)(c.R * r)),
                Clamp((int)(c.G * g)),
                Clamp((int)(c.B * b))));
         }
      return result;
   }

   private static int Clamp(int v) => v < 0 ? 0 : v > 255 ? 255 : v;
}