using System.Reflection;
using System.Text;

namespace TimeTable.Core.Helpers
{
    public static class HtmlTableGenerator
    {
        // T: סוג הנתונים (למשל TeacherModel)
        public static string GenerateTable<T>(string panelId, IEnumerable<T> data, Dictionary<string, string> columns)
        {
            if (data == null || !data.Any())
                return "<div style='padding:20px; text-align:center; color:gray;'>אין נתונים להצגה</div>";

            var sb = new StringBuilder();
            sb.Append("<table class='dock-table'>"); // מחלקת CSS שנוסיף בהמשך

            // 1. כותרות
            sb.Append("<thead><tr>");
            foreach (var colTitle in columns.Values)
            {
                sb.Append($"<th>{colTitle}</th>");
            }
            sb.Append("<th>פעולות</th>"); // עמודת כפתורים
            sb.Append("</tr></thead>");

            // 2. גוף הטבלה
            sb.Append("<tbody>");
            foreach (var item in data)
            {
                // נניח שיש שדה בשם Id לכל פריט
                var idProp = item.GetType().GetProperty("Id");
                var itemId = idProp?.GetValue(item)?.ToString() ?? "0";

                sb.Append("<tr>");

                foreach (var propName in columns.Keys)
                {
                    var prop = item.GetType().GetProperty(propName);
                    var value = prop?.GetValue(item)?.ToString() ?? "";
                    sb.Append($"<td>{value}</td>");
                }

                // כפתור עריכה שקורא ל-JS
                sb.Append($@"
                    <td style='text-align:center;'>
                        <button class='table-btn' 
                                onclick=""window.onTablePopupClick('{panelId}', '{itemId}')"">
                            ✏️
                        </button>
                    </td>");

                sb.Append("</tr>");
            }
            sb.Append("</tbody></table>");

            return sb.ToString();
        }
    }
}