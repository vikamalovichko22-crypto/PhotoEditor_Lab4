using System.Drawing;
using PhotoEditor.Core.Models;
using PhotoEditor.Core.Services;
using Xunit;

namespace PhotoEditor.Tests;

public class SerializerTests
{
   [Fact]
   public void SaveAndLoad_RoundTrip_PreservesState()
   {
      using var bmp = new Bitmap(10, 10);
      using (var g = Graphics.FromImage(bmp)) g.Clear(Color.Green);

      var doc = new PhotoDocument
      {
         Name = "test",
         Layers = { new Layer("green", bmp, 3, 4) },
         Operations = { new EditOperation("crop", new() { ["w"] = "10" }) }
      };

      var path = Path.Combine(Path.GetTempPath(), $"session_{Guid.NewGuid()}.json");
      try
      {
         var ser = new JsonSessionSerializer();
         ser.Save(doc, path);
         var loaded = ser.Load(path);

         Assert.Equal("test", loaded.Name);
         Assert.Single(loaded.Layers);
         Assert.Equal("green", loaded.Layers[0].Name);
         Assert.Equal(3, loaded.Layers[0].X);
         Assert.Equal(4, loaded.Layers[0].Y);
         using var restored = loaded.Layers[0].ToBitmap();
         Assert.Equal(10, restored.Width);
         Assert.Equal(Color.Green.ToArgb(), restored.GetPixel(0, 0).ToArgb());

         Assert.Single(loaded.Operations);
         Assert.Equal("crop", loaded.Operations[0].Type);
      }
      finally
      {
         if (File.Exists(path)) File.Delete(path);
      }
   }

   [Fact]
   public void Load_MissingFile_Throws()
   {
      var ser = new JsonSessionSerializer();
      Assert.Throws<FileNotFoundException>(() => ser.Load("nope-not-exist.json"));
   }
}