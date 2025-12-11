// Models/PopupInstance.cs
namespace TimeTable.Models
{
    public class PopupInstance
    {
        public Guid Id { get; } = Guid.NewGuid();
        public Type ComponentType { get; set; }
        public Dictionary<string, object> Parameters { get; set; }
        public string Title { get; set; }

        // תמיכה בגדלים מותאמים אישית
        public int Width { get; set; } = 500;
        public int? Height { get; set; } = null;
        public bool IsCentered { get; set; } = true;
    }
}