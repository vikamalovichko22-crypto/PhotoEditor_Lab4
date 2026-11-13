using System.Drawing;
using PhotoEditor.Core.Interfaces;

namespace PhotoEditor.Core.Services;

public class TextRenderer : ITextRenderer
{
   public Bitmap AddText(Bitmap source, string text, Point position, Font font, Color color)
   {
      if (source == null) throw new ArgumentNullException(nameof(source));
      if (font == null) throw new ArgumentNullException(nameof(font));

      var result = new Bitmap(source);
      using var g = Graphics.FromImage(result);
      g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
      using var brush = new SolidBrush(color);
      g.DrawString(text ?? "", font, brush, position);
      return result;
   }
}