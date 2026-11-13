using System.Drawing;

namespace PhotoEditor.Core.Interfaces;

public interface IImageProcessor
{
   Bitmap Crop(Bitmap source, Rectangle region);
   Bitmap Rotate(Bitmap source, float angle);
   Bitmap ApplyBrightness(Bitmap source, float factor);
   Bitmap ApplyColorShift(Bitmap source, float r, float g, float b);
}