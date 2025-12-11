namespace TimeTable.UI.Controls.BaseTools
{
    public class ToolStripTextBox : ToolStripItem
    {
        public int Width { get; set; } = 100;

        public bool ReadOnly { get; set; } = false;

        public string PlaceholderText { get; set; } = "";

        public Action<ToolStripTextBox>? OnTextChanged { get; set; }

        public void UpdateText(string newText)
        {
            if (Text != newText)
            {
                Text = newText;
                OnTextChanged?.Invoke(this);
            }
        }
    }
}