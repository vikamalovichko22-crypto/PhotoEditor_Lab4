using System.Drawing;
using System.Drawing.Imaging;
using PhotoEditor.Core.Models;
using PhotoEditor.Core.Services;

namespace DemoApp;

internal static class Program
{
   private static void Main(string[] args)
   {
      var imageProcessor = new ImageProcessor();
      var textRenderer = new PhotoEditor.Core.Services.TextRenderer();
      var pixelEditor = new PixelEditor();
      var composer = new CollageComposer();
      var serializer = new JsonSessionSerializer();

      const string sessionPath = "session.json";

      Console.WriteLine("  Просмотрщик и редактор фотографий  ");
      Console.Write("Введите полный путь к первой фотографии (или нажмите Enter для загрузки сохраненного проекта): ");
      string? inputPath = Console.ReadLine()?.Trim('"', ' ');

      Bitmap currentImage;
      PhotoDocument doc;

      if (string.IsNullOrWhiteSpace(inputPath))
      {
         // Попытка загрузить сохраненный проект
         if (File.Exists(sessionPath))
         {
            Console.WriteLine("[load] Загрузка сохраненного проекта...");
            doc = serializer.Load(sessionPath);
            if (doc.Layers.Count > 0)
            {
               currentImage = doc.Layers[0].ToBitmap();
               Console.WriteLine($"Успешно загружено из проекта: {currentImage.Width}x{currentImage.Height}");
            }
            else
            {
               Console.WriteLine("Сохраненный проект пуст.");
               return;
            }
         }
         else
         {
            Console.WriteLine("Ошибка: файл не найден и нет сохраненного проекта. Нажмите Enter для выхода.");
            Console.ReadLine();
            return;
         }
      }
      else
      {
         if (!File.Exists(inputPath))
         {
            Console.WriteLine("Ошибка: файл не найден. Нажмите Enter для выхода.");
            Console.ReadLine();
            return;
         }

         try
         {
            currentImage = new Bitmap(inputPath);
            doc = new PhotoDocument { Name = "New Project" };
            doc.Layers.Add(new Layer("base", currentImage));
            Console.WriteLine($"Успешно загружено: {currentImage.Width}x{currentImage.Height}");
         }
         catch (Exception ex)
         {
            Console.WriteLine($"Ошибка при чтении изображения: {ex.Message}");
            Console.ReadLine();
            return;
         }
      }

      bool exit = false;
      while (!exit)
      {
         Console.WriteLine("\n  МЕНЮ  ");
         Console.WriteLine("1. Обрезать (Crop)");
         Console.WriteLine("2. Повернуть на 90 градусов");
         Console.WriteLine("3. Добавить надпись (Текст)");
         Console.WriteLine("4. Фильтр: Осветление");
         Console.WriteLine("5. Фильтр: Изменение цветов");
         Console.WriteLine("6. Поменять цвет одного пикселя");
         Console.WriteLine("7. Создать коллаж");
         Console.WriteLine("8. Сохранить проект ");
         Console.WriteLine("9. Загрузить проект ");
         Console.WriteLine("10. Сохранить фото (и продолжить работу)");
         Console.WriteLine("0. Выйти из программы");
         Console.Write("Ваш выбор: ");

         string? choice = Console.ReadLine();

         try
         {
            switch (choice)
            {
               case "1":
                  Console.Write("Введите X (отступ слева): ");
                  int x = int.Parse(Console.ReadLine() ?? "0");
                  Console.Write("Введите Y (отступ сверху): ");
                  int y = int.Parse(Console.ReadLine() ?? "0");
                  Console.Write("Введите ширину: ");
                  int w = int.Parse(Console.ReadLine() ?? "100");
                  Console.Write("Введите высоту: ");
                  int h = int.Parse(Console.ReadLine() ?? "100");

                  var cropped = imageProcessor.Crop(currentImage, new Rectangle(x, y, w, h));
                  currentImage.Dispose();
                  currentImage = cropped;
                  UpdateDocLayer(doc, currentImage);
                  Console.WriteLine("Успешно обрезано!");
                  break;

               case "2":
                  var rotated = imageProcessor.Rotate(currentImage, 90);
                  currentImage.Dispose();
                  currentImage = rotated;
                  UpdateDocLayer(doc, currentImage);
                  Console.WriteLine("Успешно повернуто!");
                  break;

               case "3":
                  Console.Write("Введите текст надписи: ");
                  string text = Console.ReadLine() ?? "Текст";
                  Console.Write("Введите X: ");
                  int tx = int.Parse(Console.ReadLine() ?? "10");
                  Console.Write("Введите Y: ");
                  int ty = int.Parse(Console.ReadLine() ?? "10");

                  using (var font = new Font("Arial", 20))
                  {
                     var texted = textRenderer.AddText(currentImage, text, new Point(tx, ty), font, Color.Red);
                     currentImage.Dispose();
                     currentImage = texted;
                     UpdateDocLayer(doc, currentImage);
                  }
                  Console.WriteLine("Надпись добавлена!");
                  break;

               case "4":
                  Console.Write("Введите коэффициент (например, 1.5 для осветления): ");
                  float factor = float.Parse(Console.ReadLine() ?? "1.5");
                  var bright = imageProcessor.ApplyBrightness(currentImage, factor);
                  currentImage.Dispose();
                  currentImage = bright;
                  UpdateDocLayer(doc, currentImage);
                  Console.WriteLine("Осветление применено!");
                  break;

               case "5":
                  Console.Write("Красный канал (например, 1.5): ");
                  float r = float.Parse(Console.ReadLine() ?? "1");
                  Console.Write("Зеленый канал (например, 1.0): ");
                  float g = float.Parse(Console.ReadLine() ?? "1");
                  Console.Write("Синий канал (например, 0.5): ");
                  float b = float.Parse(Console.ReadLine() ?? "1");

                  var shifted = imageProcessor.ApplyColorShift(currentImage, r, g, b);
                  currentImage.Dispose();
                  currentImage = shifted;
                  UpdateDocLayer(doc, currentImage);
                  Console.WriteLine("Цвета изменены!");
                  break;

               case "6":
                  Console.Write("Введите X пикселя: ");
                  int px = int.Parse(Console.ReadLine() ?? "0");
                  Console.Write("Введите Y пикселя: ");
                  int py = int.Parse(Console.ReadLine() ?? "0");

                  var edited = pixelEditor.SetPixel(currentImage, px, py, Color.Lime);
                  currentImage.Dispose();
                  currentImage = edited;
                  UpdateDocLayer(doc, currentImage);
                  Console.WriteLine("Пиксель изменен на ярко-зеленый!");
                  break;

               case "7":
                  Console.WriteLine("Создание коллажа.");
                  Console.WriteLine("Введите пути к фотографиям через пробел (например: C:\\1.jpg C:\\2.png):");
                  string? input = Console.ReadLine();
                  if (string.IsNullOrWhiteSpace(input)) break;

                  var paths = input.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries)
                                   .Select(p => p.Trim('"'))
                                   .ToList();

                  var imagesBytes = new List<byte[]>();

                  foreach (var path in paths)
                  {
                     if (File.Exists(path))
                     {
                        imagesBytes.Add(File.ReadAllBytes(path));
                     }
                     else
                     {
                        Console.WriteLine($"Внимание: файл {path} не найден и будет пропущен.");
                     }
                  }

                  if (imagesBytes.Count == 0)
                  {
                     Console.WriteLine("Ошибка: не найдено ни одной картинки для коллажа.");
                     break;
                  }

                  Console.Write($"Введите количество столбцов в коллаже (от 1 до {imagesBytes.Count}): ");
                  if (!int.TryParse(Console.ReadLine(), out int columns) || columns < 1 || columns > imagesBytes.Count)
                  {
                     columns = 1;
                  }

                  int cellSize = 400;
                  var collageBytes = composer.Compose(imagesBytes, columns, cellSize, cellSize);

                  using (var ms = new MemoryStream(collageBytes))
                  {
                     currentImage.Dispose();
                     currentImage = new Bitmap(ms);
                     UpdateDocLayer(doc, currentImage);
                  }

                  Console.WriteLine($"Коллаж из {imagesBytes.Count} фото успешно создан!");
                  break;

               case "8":
                  UpdateDocLayer(doc, currentImage);
                  serializer.Save(doc, sessionPath);
                  Console.WriteLine($"[save] Проект успешно сохранен в {Path.GetFullPath(sessionPath)}");
                  break;

               case "9":
                  if (File.Exists(sessionPath))
                  {
                     var loadedDoc = serializer.Load(sessionPath);
                     if (loadedDoc.Layers.Count > 0)
                     {
                        currentImage.Dispose();
                        currentImage = loadedDoc.Layers[0].ToBitmap();
                        doc = loadedDoc;
                        Console.WriteLine("[load] Проект успешно загружен из файла!");
                     }
                     else
                     {
                        Console.WriteLine("Файл проекта пуст.");
                     }
                  }
                  else
                  {
                     Console.WriteLine("Ошибка: файл сохранения не найден. Сначала сохраните проект (пункт 8).");
                  }
                  break;

               case "10":
                  Console.Write("Введите путь для сохранения текущего фото (например, C:\\result.png): ");
                  string outputPath = Console.ReadLine()?.Trim('"', ' ');
                  if (string.IsNullOrWhiteSpace(outputPath)) outputPath = "result.png";

                  try
                  {
                     currentImage.Save(outputPath, ImageFormat.Png);
                     Console.WriteLine($"[output] Фото успешно сохранено в {outputPath}");
                     Console.WriteLine("Вы можете продолжить редактирование в меню.");
                  }
                  catch (Exception ex)
                  {
                     Console.WriteLine($"Ошибка при сохранении: {ex.Message}");
                  }
                  break;

               case "0":
                  exit = true;
                  Console.WriteLine("Выход из программы...");
                  break;

               default:
                  Console.WriteLine("Неверный выбор.");
                  break;
            }
         }
         catch (Exception ex)
         {
            Console.WriteLine($"Ошибка при выполнении операции: {ex.Message}");
         }
      }

      currentImage.Dispose();
      Console.WriteLine("Нажмите Enter для завершения.");
      Console.ReadLine();
   }

   private static void UpdateDocLayer(PhotoDocument doc, Bitmap currentImage)
   {
      if (doc.Layers.Count == 0)
      {
         doc.Layers.Add(new Layer("base", currentImage));
      }
      else
      {
         doc.Layers[0] = new Layer("base", currentImage);
      }
   }
}