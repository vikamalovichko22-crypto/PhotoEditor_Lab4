using System.Drawing;
using PhotoEditor.Core.Interfaces;

namespace PhotoEditor.Core.Services;

public class PixelEditor : IPixelEditor
{
   public Bitmap SetPixel(Bitmap source, int x, int y, Color color)
   {
      if (source == null) throw new ArgumentNullException(nameof(source));
      if (x < 0 || y < 0 || x >= source.Width || y >= source.Height)
         throw new ArgumentOutOfRangeException("Pixel coordinates out of bounds");

      var result = new Bitmap(source);
      result.SetPixel(x, y, color);
      return result;
   }

   public Bitmap ApplyRegionFilter(Bitmap source, Rectangle region, Func<Color, Color> transform)
   {
      if (source == null) throw new ArgumentNullException(nameof(source));
      if (transform == null) throw new ArgumentNullException(nameof(transform));

      var safe = Rectangle.Intersect(new Rectangle(0, 0, source.Width, source.Height), region);
      var result = new Bitmap(source);
      for (int y = safe.Top; y < safe.Bottom; y++)
         for (int x = safe.Left; x < safe.Right; x++)
         {
            result.SetPixel(x, y, transform(source.GetPixel(x, y)));
         }
      return result;
   }
}