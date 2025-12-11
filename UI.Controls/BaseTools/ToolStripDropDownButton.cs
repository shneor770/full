namespace TimeTable.UI.Controls.BaseTools;

public class ToolStripDropDownButton : ToolStripItem
{
    // הרשימה של הבנים (תת-אייטמים)
    public List<ToolStripItem> DropDownItems { get; set; } = new List<ToolStripItem>();

    // מצב פנימי ל-UI בלבד (האם התפריט פתוח)
    public bool IsDropDownOpen { get; set; } = false;
}