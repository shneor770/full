using TimeTable.UI.Controls.BaseTools;

namespace TimeTable.UI.Actions
{
    public static class MainToolbar
    {
        public static List<ToolStripItem> GetItems()
        {
            var items = new List<ToolStripItem>();

            // מורים
            items.Add(new ToolStripButton
            {
                Tag = "Teachers",
                Text = "מורים",
                ImageUrl = "https://img.icons8.com/color/48/classroom.png"
            });

            // מקצועות
            items.Add(new ToolStripButton
            {
                Tag = "Subjects",
                Text = "מקצועות",
                ImageUrl = "https://img.icons8.com/color/48/books.png"
            });

            // כיתות
            items.Add(new ToolStripButton
            {
                Tag = "Classes",
                Text = "כיתות",
                ImageUrl = "https://img.icons8.com/color/48/group.png"
            });

            // חדרים
            items.Add(new ToolStripButton
            {
                Tag = "Rooms",
                Text = "חדרים",
                ImageUrl = "https://img.icons8.com/color/48/room.png"
            });

            items.Add(new ToolStripButton
            {
                Tag = "Schedule",
                Text = "גיליון לימודים",
                ImageUrl = "https://img.icons8.com/color/48/calendar--v1.png"
            });

            items.Add(new ToolStripSeparator());

            items.Add(new ToolStripButton
            {
                Tag = "",
                Text = "עריכה של היעדרויות ותוספות",
                ImageUrl = "https://img.icons8.com/color/48/edit-file.png"
            });

            items.Add(new ToolStripButton
            {
                Tag = "",
                Text = "עריכה של מבחנים",
                ImageUrl = "https://img.icons8.com/color/48/survey.png"
            });

            items.Add(new ToolStripButton
            {
                Tag = "",
                Text = "עריכה של כל המבחנים",
                ImageUrl = "https://img.icons8.com/color/48/exam.png"
            });

            items.Add(new ToolStripButton
            {
                Tag = "",
                Text = "עריכה של אירועים",
                ImageUrl = "https://img.icons8.com/color/48/planner.png"
            });

            items.Add(new ToolStripButton
            {
                Tag = "",
                Text = "ניהול תשלומים",
                ImageUrl = "https://img.icons8.com/color/48/money-bag.png"
            });

            return items;
        }
    }
}