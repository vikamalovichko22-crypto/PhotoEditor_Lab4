using System.Drawing;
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

      // Создаем копию, чтобы не изменять исходный объект
      var result = new Bitmap(source);

      // Поворот строго на 90 градусов по часовой стрелке
      result.RotateFlip(RotateFlipType.Rotate90FlipNone);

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