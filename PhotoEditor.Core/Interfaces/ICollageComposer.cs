using System.Drawing;

namespace PhotoEditor.Core.Interfaces;

public interface ICollageComposer
{
   // Принимает массив картинок в байтах, количество столбцов и размер одной ячейки (ширина и высота)
   byte[] Compose(IReadOnlyList<byte[]> sources, int columns, int cellWidth, int cellHeight);
}