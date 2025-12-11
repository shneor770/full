using TimeTable.Services;

namespace TimeTable.TestModels
{
    public class EditorAction
    {
        public string Label { get; set; }
        public string CssClass { get; set; } = "btn-secondary";

        public Action<PopupService> OnClick { get; set; }
    }
}