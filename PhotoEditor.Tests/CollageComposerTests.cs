using System.Drawing;
using PhotoEditor.Core.Services;
using Xunit;

namespace PhotoEditor.Tests;

public class CollageComposerTests
{
   [Fact]
   public void Compose_TwoImages_ReturnsCorrectCanvasSize()
   {
      // Создаем две картинки и конвертируем их в байты (PNG)
      byte[] img1;
      byte[] img2;
      using (var bmp = new Bitmap(50, 50))
      using (var g = Graphics.FromImage(bmp))
      {
         g.Clear(Color.Red);
         img1 = PhotoEditor.Core.Models.BitmapConverter.ToPngBytes(bmp);
      }
      using (var bmp = new Bitmap(50, 50))
      using (var g = Graphics.FromImage(bmp))
      {
         g.Clear(Color.Blue);
         img2 = PhotoEditor.Core.Models.BitmapConverter.ToPngBytes(bmp);
      }

      var composer = new CollageComposer();

      //  метод принимает: список байтов, столбцы, ширину ячейки, высоту ячейки
      byte[] resultBytes = composer.Compose(new[] { img1, img2 }, 2, 100, 100);

      // Конвертируем результат обратно в Bitmap для проверки
      using var result = PhotoEditor.Core.Models.BitmapConverter.FromPngBytes(resultBytes);

      Assert.Equal(200, result.Width);
      Assert.Equal(100, result.Height);
      Assert.Equal(Color.Red.ToArgb(), result.GetPixel(10, 10).ToArgb());
      Assert.Equal(Color.Blue.ToArgb(), result.GetPixel(110, 10).ToArgb());
   }

   [Fact]
   public void Compose_InvalidCanvas_Throws()
   {
      var composer = new CollageComposer();
      // Передаем пустой список и нулевые размеры, ожидаем ошибку
      Assert.Throws<ArgumentException>(() =>
          composer.Compose(new List<byte[]>(), 1, 0, 10));
   }
}