namespace TimeTable.UI.Controls.BaseTools
{
    public abstract class ToolStripItem
    {
        public string Text { get; set; } = "";
        public string? ImageUrl { get; set; }
        public bool Enabled { get; set; } = true;
        public bool Visible { get; set; } = true;
        public object? Tag { get; set; } // לשמירת מידע כללי כמו ב-WinForms

        // פעולה שתקרה בלחיצה (עבור כפתורים או פריטי תפריט)
        public Action<ToolStripItem>? OnClick { get; set; }

        public void PerformClick()
        {
            if (Enabled && OnClick != null)
            {
                OnClick.Invoke(this);
            }
        }
    }
}