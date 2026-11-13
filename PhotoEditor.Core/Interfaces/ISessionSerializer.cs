using PhotoEditor.Core.Models;

namespace PhotoEditor.Core.Interfaces;

public interface ISessionSerializer
{
   void Save(PhotoDocument document, string filePath);
   PhotoDocument Load(string filePath);
}