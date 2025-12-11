// Models/PopupInstance.cs
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using TimeTable.UI.Controls.BaseTools;

namespace TimeTable.UI.Controls.Menu
{
    public partial class WinFormsMenu
    {
        [Parameter] public bool ShowText { get; set; } = true; // ברירת מחדל: מציג טקסט

        [Parameter] public List<ToolStripItem> Items { get; set; } = new();

        // --- פרמטר חדש לתמיכה בעברית ---
        [Parameter] public bool EnableRtl { get; set; } = false;

        private RenderFragment RenderMenuItem(ToolStripItem item) => builder =>
        {
            if (!item.Visible) return;

            if (item is ToolStripSeparator)
            {
                builder.OpenElement(0, "div");
                builder.AddAttribute(1, "class", "wf-menu-separator");
                builder.CloseElement();
                return;
            }

            if (item is ToolStripDropDownButton subDd)
            {
                builder.OpenElement(10, "div");
                builder.AddAttribute(11, "class", $"wf-dropdown-item {(subDd.Enabled ? "" : "disabled")}");
                builder.AddAttribute(12, "onclick", EventCallback.Factory.Create(this, (MouseEventArgs e) => ToggleSubMenu(subDd)));
                builder.AddEventStopPropagationAttribute(13, "onclick", true);

                if (!string.IsNullOrEmpty(subDd.ImageUrl))
                {
                    builder.OpenElement(14, "img");
                    builder.AddAttribute(15, "src", subDd.ImageUrl);
                    builder.AddAttribute(16, "class", "wf-icon");
                    builder.CloseElement();
                }
                else
                {
                    builder.OpenElement(17, "span");
                    builder.AddAttribute(18, "class", "wf-spacer");
                    builder.CloseElement();
                }

                builder.OpenElement(19, "span");
                builder.AddAttribute(20, "class", "wf-text");
                builder.AddContent(21, subDd.Text);
                builder.CloseElement();

                // --- לוגיקת החץ המעודכנת לעברית ---
                builder.OpenElement(22, "span");
                builder.AddAttribute(23, "class", "wf-arrow");
                // אם אנחנו בעברית - חץ שמאלה, אחרת חץ ימינה
                builder.AddContent(24, EnableRtl ? "◀" : "▶");
                builder.CloseElement();
                // ------------------------------------

                if (subDd.IsDropDownOpen)
                {
                    builder.OpenElement(25, "div");
                    builder.AddAttribute(26, "class", "wf-dropdown-menu submenu");
                    foreach (var grandChild in subDd.DropDownItems)
                    {
                        builder.AddContent(27, RenderMenuItem(grandChild));
                    }
                    builder.CloseElement();
                }

                builder.CloseElement();
                return;
            }

            if (item is ToolStripButton subBtn)
            {
                builder.OpenElement(30, "div");
                builder.AddAttribute(31, "class", $"wf-dropdown-item {(subBtn.Enabled ? "" : "disabled")}");
                builder.AddAttribute(32, "onclick", EventCallback.Factory.Create(this, () => HandleSubItemClick(subBtn)));
                builder.AddEventStopPropagationAttribute(33, "onclick", true);

                if (!string.IsNullOrEmpty(subBtn.ImageUrl))
                {
                    builder.OpenElement(34, "img");
                    builder.AddAttribute(35, "src", subBtn.ImageUrl);
                    builder.AddAttribute(36, "class", "wf-icon");
                    builder.CloseElement();
                }
                else
                {
                    builder.OpenElement(37, "span");
                    builder.AddAttribute(38, "class", "wf-spacer");
                    builder.CloseElement();
                }

                builder.OpenElement(39, "span");
                builder.AddAttribute(40, "class", "wf-text");
                builder.AddContent(41, subBtn.Text);
                builder.CloseElement();

                builder.CloseElement();
            }
        };

        protected bool IsAnyDropDownOpen => Items.OfType<ToolStripDropDownButton>().Any(x => x.IsDropDownOpen);

        private void ToggleMenu(ToolStripDropDownButton btn)
        {
            if (!btn.Enabled) return;
            bool wasOpen = btn.IsDropDownOpen;
            CloseAllMenus();
            btn.IsDropDownOpen = !wasOpen;
        }

        private void ToggleSubMenu(ToolStripDropDownButton btn)
        {
            if (!btn.Enabled) return;
            btn.IsDropDownOpen = !btn.IsDropDownOpen;
        }

        private void HandleButtonClick(ToolStripItem item)
        {
            CloseAllMenus();
            item.PerformClick();
        }

        private void HandleSubItemClick(ToolStripItem item)
        {
            if (!item.Enabled) return;
            item.PerformClick();
            CloseAllMenus();
        }

        private void CloseAllMenus()
        {
            void CloseRecursive(List<ToolStripItem> list)
            {
                foreach (var item in list)
                {
                    if (item is ToolStripDropDownButton dd)
                    {
                        dd.IsDropDownOpen = false;
                        CloseRecursive(dd.DropDownItems);
                    }
                }
            }
            CloseRecursive(Items);
        }
    }
}