// Models/PopupOptions.cs
namespace TimeTable.Models
{
    /// <summary>
    /// אפשרויות מתקדמות לפתיחת פופאפ
    /// </summary>
    public class PopupOptions
    {
        public int Width { get; set; } = 500;
        public int? Height { get; set; } = null;
        public bool IsCentered { get; set; } = true;
        public string Title { get; set; } = "";
    }
}