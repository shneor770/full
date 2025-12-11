using Microsoft.JSInterop;
using TimeTable.Services;
using TimeTable.UI.Interfaces;

namespace TimeTable.UI.Utils
{
    public class WindowManager : IDisposable
    {
        private readonly IJSRuntime _js;
        private readonly PopupService _popupService;
        private DotNetObjectReference<WindowManager>? _objRef;

        // שמירת הפאנלים הפעילים לגישה מהירה
        private readonly Dictionary<string, IPanel> _activePanels = new();

        public WindowManager(IJSRuntime js, PopupService popupService)
        {
            _js = js;
            _popupService = popupService;
        }

        /// <summary>
        /// אתחול המערכת
        /// </summary>
        public async Task Initialize(object containerElement)
        {
            _objRef = DotNetObjectReference.Create(this);
            // תיקון קריטי: העברת ה-objRef ישירות ל-JS
            await _js.InvokeVoidAsync("dockviewInterop.initDockview", containerElement, _objRef);
        }

        /// <summary>
        /// פתיחת פאנל - דרך מרכזית יחידה
        /// </summary>
        public async Task OpenPanelAsync(IPanel panel)
        {
            // שמירת הפאנל לניהול עתידי
            if (!_activePanels.ContainsKey(panel.Id))
            {
                _activePanels[panel.Id] = panel;
            }

            // קריאה ישירה ל-JS
            bool panelExists = await _js.InvokeAsync<bool>("dockviewInterop.panelExists", panel.Id);

            if (panelExists)
            {
                Console.WriteLine($"🔄 ניווט לפאנל קיים: {panel.Title}");
                await _js.InvokeAsync<bool>("dockviewInterop.showPanel", panel.Id);
            }
            else
            {
                Console.WriteLine($"➕ הוספת פאנל חדש: {panel.Title}");
                await _js.InvokeAsync<bool>("dockviewInterop.addPanel",
                    panel.Id,
                    panel.Title,
                    panel.Content,
                    panel.Icon,
                    panel.IsBottomPanel,
                    !panel.IsBottomPanel);
            }
        }

        /// <summary>
        /// סגירת פאנל
        /// </summary>
        public async Task ClosePanelAsync(string panelId)
        {
            if (_activePanels.ContainsKey(panelId))
            {
                await _js.InvokeVoidAsync("dockviewInterop.closePanel", panelId);
                _activePanels.Remove(panelId);
                Console.WriteLine($"❌ פאנל {panelId} נסגר");
            }
        }

        /// <summary>
        /// בדיקה אם פאנל פתוח
        /// </summary>
        public bool IsPanelOpen(string panelId)
        {
            return _activePanels.ContainsKey(panelId);
        }

        // --- JSInvokable Methods - נקראות מ-JavaScript ---

        /// <summary>
        /// פתיחת פופאפ מתוך פאנל (נקרא מ-JS)
        /// </summary>
        [JSInvokable]
        public void OpenPanelPopup(string panelId)
        {
            if (_activePanels.TryGetValue(panelId, out var panel))
            {
                if (panel.PopupComponentType != null)
                {
                    // וידוא שהפופאפ ממש את IPopup
                    if (!typeof(IDialog).IsAssignableFrom(panel.PopupComponentType))
                    {
                        Console.WriteLine($"❌ שגיאה: {panel.PopupComponentType.Name} לא ממש את IPopup!");
                        return;
                    }

                    // שימוש בפורמט החדש: Show(type, params, title)
                    _popupService.Show(
                        panel.PopupComponentType,
                        panel.GetPopupParameters(),
                        $"פעולות עבור {panel.Title}"
                    );
                }
                else
                {
                    Console.WriteLine($"⚠️ אין פופאפ מוגדר עבור {panelId}");
                }
            }
        }

        /// <summary>
        /// חיפוש בפאנל (נקרא מ-JS)
        /// </summary>
        [JSInvokable]
        public async Task SearchPanel(string panelId, string query)
        {
            if (_activePanels.TryGetValue(panelId, out var panel))
            {
                string newContent = panel.PerformSearch(query);
                await _js.InvokeVoidAsync("dockviewInterop.updatePanelContent", panelId, newContent);
            }
        }

        /// <summary>
        /// לחיצה על שורה בטבלה (נקרא מ-JS)
        /// </summary>
        [JSInvokable]
        public void HandleRowClick(string panelId, string itemId)
        {
            if (_activePanels.TryGetValue(panelId, out var panel))
            {
                panel.OnRowClick(itemId, _popupService);
            }
        }

        public void Dispose()
        {
            _objRef?.Dispose();
        }
    }
}