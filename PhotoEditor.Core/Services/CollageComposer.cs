using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using PhotoEditor.Core.Interfaces;

namespace PhotoEditor.Core.Services;

public class CollageComposer : ICollageComposer
{
   public byte[] Compose(IReadOnlyList<byte[]> sources, int columns, int cellWidth, int cellHeight)
   {
      if (sources == null || sources.Count == 0)
         throw new ArgumentException("Укажите фотографии для коллажа.");
      if (columns < 1 || columns > sources.Count)
         throw new ArgumentException("Укажите число столбцов от 1 до числа фото.");
      if (cellWidth <= 0 || cellHeight <= 0)
         throw new ArgumentException("Размеры ячейки должны быть положительными.");

      // Вычисляем количество строк (с округлением вверх)
      int rows = (sources.Count - 1) / columns + 1;
      int width = columns * cellWidth;
      int height = rows * cellHeight;

      using var result = new Bitmap(width, height, PixelFormat.Format32bppArgb);
      using (var graphics = Graphics.FromImage(result))
      using (var attributes = new ImageAttributes())
      {
         graphics.CompositingMode = CompositingMode.SourceCopy;
         graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
         graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;

         // Предотвращает появление прозрачных или белых пикселей на стыках
         attributes.SetWrapMode(WrapMode.TileFlipXY);

         for (int i = 0; i < sources.Count; i++)
         {
            using var ms = new MemoryStream(sources[i]);
            using var image = Image.FromStream(ms);

            int row = i / columns;
            int column = i % columns;

            // Если это последняя строка и в ней меньше фото, чем столбцов,
            // то они растягиваются на всю ширину холста поровну.
            int countInRow = Math.Min(columns, sources.Count - row * columns);

            int left = (int)((long)column * width / countInRow);
            int right = (int)((long)(column + 1) * width / countInRow);
            var destination = new Rectangle(left, row * cellHeight, right - left, cellHeight);

            // Вычисляем масштаб, чтобы картинка заполнила ячейку полностью (без белых полей)
            double scale = Math.Max((double)destination.Width / image.Width,
                (double)destination.Height / image.Height);

            float sourceWidth = (float)(destination.Width / scale);
            float sourceHeight = (float)(destination.Height / scale);

            // Центрируем картинку внутри ячейки
            float sourceX = (image.Width - sourceWidth) / 2;
            float sourceY = (image.Height - sourceHeight) / 2;

            // Рисуем
            graphics.DrawImage(image, destination, sourceX, sourceY, sourceWidth, sourceHeight,
                GraphicsUnit.Pixel, attributes);
         }
      }

      // Сохраняем в байты (PNG)
      using var outStream = new MemoryStream();
      result.Save(outStream, ImageFormat.Png);
      return outStream.ToArray();
   }
}