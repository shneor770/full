// Models/IPanel.cs
using Microsoft.AspNetCore.Components;
using TimeTable.Services;

namespace TimeTable.UI.Dialogs
{
    public partial class EditUserForm
    {
        [Parameter] public int UserId { get; set; }
        [Inject] PopupService PopupService { get; set; }

        // מימוש IPopup - הגדרת גדלים
        public string Title { get; set; } = "דיאלוג";
        public int Width => 400;
        public int? Height => 300;
        public bool IsCentered => true;

        void Save()
        {
            PopupService.Close();
        }
    }
}