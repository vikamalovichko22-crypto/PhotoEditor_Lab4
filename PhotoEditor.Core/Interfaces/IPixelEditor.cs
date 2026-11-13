using System.Drawing;

namespace PhotoEditor.Core.Interfaces;

public interface IPixelEditor
{
   Bitmap SetPixel(Bitmap source, int x, int y, Color color);
   Bitmap ApplyRegionFilter(Bitmap source, Rectangle region, Func<Color, Color> transform);
}