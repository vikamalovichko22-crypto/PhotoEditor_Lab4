using System.Drawing;
using PhotoEditor.Core.Services;
using Xunit;

namespace PhotoEditor.Tests;

public class TextRendererTests
{
   [Fact]
   public void AddText_ReturnsSameSize()
   {
      using var src = new Bitmap(100, 50);
      using (var g = Graphics.FromImage(src)) g.Clear(Color.White);
      var renderer = new PhotoEditor.Core.Services.TextRenderer();
      using var font = new Font("Arial", 12);
      using var result = renderer.AddText(src, "Hello", new Point(5, 5), font, Color.Black);

      Assert.Equal(100, result.Width);
      Assert.Equal(50, result.Height);
   }
}