using System.Drawing;

namespace PhotoEditor.Core.Interfaces;

public interface ITextRenderer
{
   Bitmap AddText(Bitmap source, string text, Point position, Font font, Color color);
}