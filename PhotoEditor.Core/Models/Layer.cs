using System.Drawing;

namespace PhotoEditor.Core.Models;

//Слой изображения с позицией на холсте
public class Layer
{
   public string Name { get; set; } = "layer";
   public byte[] ImageData { get; set; } = Array.Empty<byte>(); // PNG bytes
   public int X { get; set; }
   public int Y { get; set; }

   public Layer() { }

   public Layer(string name, Bitmap bitmap, int x = 0, int y = 0)
   {
      Name = name;
      ImageData = BitmapConverter.ToPngBytes(bitmap);
      X = x;
      Y = y;
   }

   public Bitmap ToBitmap() => BitmapConverter.FromPngBytes(ImageData);
}