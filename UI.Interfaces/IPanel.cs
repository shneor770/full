// Models/IPanel.cs
using TimeTable.Services;

namespace TimeTable.UI.Interfaces
{
    public interface IPanel
    {
        string Id { get; }
        string Title { get; }
        string Content { get; }
        string Icon { get; }
        bool IsBottomPanel { get; }
        Type? PopupComponentType { get; }
        Dictionary<string, object> GetPopupParameters();
        string PerformSearch(string query);
        void OnRowClick(string itemId, PopupService popupService);
    }
}