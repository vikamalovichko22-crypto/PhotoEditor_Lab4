using System.Drawing;
using PhotoEditor.Core.Services;
using Xunit;

namespace PhotoEditor.Tests;

public class PixelEditorTests
{
   [Fact]
   public void SetPixel_ChangesColor()
   {
      using var src = new Bitmap(5, 5);
      using (var g = Graphics.FromImage(src)) g.Clear(Color.White);
      var editor = new PixelEditor();
      using var result = editor.SetPixel(src, 2, 2, Color.Red);
      Assert.Equal(Color.Red.ToArgb(), result.GetPixel(2, 2).ToArgb());
   }

   [Fact]
   public void SetPixel_OutOfBounds_Throws()
   {
      using var src = new Bitmap(5, 5);
      var editor = new PixelEditor();
      Assert.Throws<ArgumentOutOfRangeException>(() => editor.SetPixel(src, 10, 10, Color.Red));
   }

   [Fact]
   public void ApplyRegionFilter_InvertsRegionOnly()
   {
      using var src = new Bitmap(4, 4);
      using (var g = Graphics.FromImage(src)) g.Clear(Color.White);
      var editor = new PixelEditor();
      using var result = editor.ApplyRegionFilter(
          src, new Rectangle(0, 0, 2, 2), c => Color.FromArgb(255 - c.R, 255 - c.G, 255 - c.B));

      Assert.Equal(Color.Black.ToArgb(), result.GetPixel(0, 0).ToArgb());
      Assert.Equal(Color.White.ToArgb(), result.GetPixel(3, 3).ToArgb());
   }
}