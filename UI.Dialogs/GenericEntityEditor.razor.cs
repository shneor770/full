using Microsoft.AspNetCore.Components;
using TimeTable.Services;
using TimeTable.TestModels;
using TimeTable.UI.Interfaces;

namespace TimeTable.UI.Dialogs
{
    public partial class GenericEntityEditor : IDialog
    {
        [Inject] PopupService PopupService { get; set; } = default!;

        [Parameter] public string EntityName { get; set; } = "פריט";
        [Parameter] public Dictionary<string, string> Properties { get; set; } = new();
        [Parameter] public List<EditorAction> Actions { get; set; } = new();

        [Parameter] public string? PopupTitle { get; set; }
        [Parameter] public int? PopupWidth { get; set; }
        [Parameter] public int? PopupHeight { get; set; }
        [Parameter] public bool? PopupCentered { get; set; }

        public string Title { get; set; } = "dIalog";
        public int Width => PopupWidth ?? 450;
        public int? Height => PopupHeight;
        public bool IsCentered => PopupCentered ?? true;

        private void Save()
        {
            Console.WriteLine($"Saving {EntityName}...");
            PopupService.Close();
        }

        private void Cancel() => PopupService.Close();
    }
}