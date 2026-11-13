namespace PhotoEditor.Core.Models;

//Корневой объект состояния сессии. Сериализуется целиком.
public class PhotoDocument
{
   public string Name { get; set; } = "Untitled";
   public List<Layer> Layers { get; set; } = new();
   public List<EditOperation> Operations { get; set; } = new();
}