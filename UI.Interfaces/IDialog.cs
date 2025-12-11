// Models/IPopup.cs
namespace TimeTable.UI.Interfaces
{
    public interface IDialog
    {
        string Title { get; set; }

        int Width { get; }

        int? Height { get; }

        bool IsCentered { get; }
    }
}