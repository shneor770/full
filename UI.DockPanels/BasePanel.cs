// Models/WinForms/BasePanel.cs
using TimeTable.Services;
using TimeTable.UI.Interfaces;

namespace TimeTable.ui.DockPanels
{
    /// <summary>
    /// מחלקת בסיס לכל הפאנלים במערכת
    /// מספקת ברירות מחדל והתנהגות משותפת
    /// </summary>
    public abstract class BasePanel : IPanel
    {
        // תכונות חובה - כל פאנל חייב להגדיר
        public abstract string Id { get; }
        public abstract string Title { get; }
        public abstract string Content { get; }
        public abstract string Icon { get; }

        // ברירות מחדל - ניתן לדרוס

        /// <summary>
        /// ברירת מחדל: רוב הפאנלים נפתחים בחלק העליון
        /// </summary>
        public virtual bool IsBottomPanel => false;

        /// <summary>
        /// ברירת מחדל: אין פופאפ (פאנלים פשוטים)
        /// </summary>
        public virtual Type? PopupComponentType => null;

        /// <summary>
        /// ברירת מחדל: אין פרמטרים לפופאפ
        /// </summary>
        public virtual Dictionary<string, object> GetPopupParameters() => new();

        /// <summary>
        /// ברירת מחדל: החזרת התוכן המלא ללא סינון
        /// </summary>
        public virtual string PerformSearch(string query) => Content;

        /// <summary>
        /// ברירת מחדל: אין פעולה בלחיצה על שורה
        /// </summary>
        public virtual void OnRowClick(string itemId, PopupService popupService) { }
    }
}