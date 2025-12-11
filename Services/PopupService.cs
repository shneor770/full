// Services/PopupService.cs
using TimeTable.Models;
using TimeTable.UI.Interfaces;

namespace TimeTable.Services
{
    public class PopupService
    {
        private readonly List<PopupInstance> _popups = new();
        public event Action? OnChange;
        public IReadOnlyList<PopupInstance> Popups => _popups;

        /// <summary>
        /// פתיחת פופאפ - הגדלים נקראים מה-IPopup של הקומפוננטה
        /// </summary>
        public void Show(Type componentType, Dictionary<string, object>? parameters = null, string? title = null)
        {
            // וידוא שהקומפוננטה מממשת IPopup
            if (!typeof(IDialog).IsAssignableFrom(componentType))
            {
                throw new InvalidOperationException(
                    $"הקומפוננטה {componentType.Name} חייבת לממש את IPopup!"
                );
            }

            var finalParams = parameters ?? new Dictionary<string, object>();

            // ניסיון לקרוא גדלים מהקומפוננטה
            int width = 500;
            int? height = null;
            bool isCentered = true;

            try
            {
                // יצירת instance זמני עם ה-Parameters כדי לחשב גדלים
                var instance = Activator.CreateInstance(componentType) as IDialog;
                if (instance != null)
                {
                    // הזרקת ה-Parameters לקומפוננטה
                    foreach (var param in finalParams)
                    {
                        var prop = componentType.GetProperty(param.Key);
                        if (prop != null && prop.CanWrite)
                        {
                            prop.SetValue(instance, param.Value);
                        }
                    }

                    // עכשיו קוראים את הגדלים (אחרי שה-Parameters הוזרקו)
                    width = instance.Width;
                    height = instance.Height;
                    isCentered = instance.IsCentered;
                }
            }
            catch
            {
                // אם נכשל, משתמשים בברירות מחדל
            }

            _popups.Add(new PopupInstance
            {
                ComponentType = componentType,
                Parameters = finalParams,
                Title = title ?? componentType.Name,
                Width = width,
                Height = height,
                IsCentered = isCentered
            });

            OnChange?.Invoke();
        }

        public void Close()
        {
            if (_popups.Any())
            {
                _popups.RemoveAt(_popups.Count - 1);
                OnChange?.Invoke();
            }
        }

        public void CloseAll()
        {
            _popups.Clear();
            OnChange?.Invoke();
        }
    }
}