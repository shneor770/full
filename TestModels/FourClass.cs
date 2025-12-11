// Models/WinForms/FourClass.cs
using TimeTable.Core.Helpers;
using TimeTable.Services;
using TimeTable.ui.DockPanels;
using TimeTable.UI.Dialogs;

namespace TimeTable.TestModels
{
    public class TeacherPanel : BasePanel
    {
        public override string Id => "teachers";
        public override string Title => "מורים";
        public override string Icon => "👨‍🏫";
        public override Type? PopupComponentType => typeof(GenericEntityEditor);

        private List<TeacherModel> _allTeachers = new()
        {
            new TeacherModel { Id = 101, Name = "ישראל ישראלי", Subject = "מתמטיקה", Phone = "050-1111111" },
            new TeacherModel { Id = 102, Name = "שרה כהן", Subject = "אנגלית", Phone = "052-2222222" },
            new TeacherModel { Id = 103, Name = "משה לוי", Subject = "היסטוריה", Phone = "054-3333333" },
            new TeacherModel { Id = 104, Name = "דוד המלך", Subject = "תנ''ך", Phone = "050-4444444" },
        };

        private Dictionary<string, string> _columns = new()
        {
            { "Name", "שם מלא" },
            { "Subject", "מקצוע" },
            { "Phone", "טלפון" }
        };

        public override string Content => HtmlTableGenerator.GenerateTable(Id, _allTeachers, _columns);

        public override string PerformSearch(string query)
        {
            if (string.IsNullOrWhiteSpace(query))
                return HtmlTableGenerator.GenerateTable(Id, _allTeachers, _columns);

            var filtered = _allTeachers.Where(t =>
                t.Name.Contains(query) ||
                t.Subject.Contains(query)
            ).ToList();

            return HtmlTableGenerator.GenerateTable(Id, filtered, _columns);
        }

        public override void OnRowClick(string itemId, PopupService popupService)
        {
            var id = int.Parse(itemId);
            var teacher = _allTeachers.FirstOrDefault(t => t.Id == id);

            if (teacher != null)
            {
                var props = new Dictionary<string, string>
                {
                    { "שם מלא", teacher.Name },
                    { "מקצוע", teacher.Subject },
                    { "טלפון", teacher.Phone }
                };

                var parameters = new Dictionary<string, object>
                {
                    { "EntityName", "עריכת מורה" },
                    { "Properties", props },
                    // גדלים דרך Parameters - נקראים ע"י IPopup
                    { "PopupWidth", 550 },
                    { "PopupHeight", 350 }
                };

                popupService.Show(typeof(GenericEntityEditor), parameters, $"עריכת {teacher.Name}");
            }
        }

        public override Dictionary<string, object> GetPopupParameters()
        {
            var teacherData = new Dictionary<string, string>
            {
                { "שם מלא", "ישראל ישראלי" },
                { "תעודת זהות", "123456789" }
            };

            var mainActions = new List<EditorAction>();

            mainActions.Add(new EditorAction
            {
                Label = "📜 היסטוריה",
                CssClass = "btn-info",
                OnClick = (service) =>
                {
                    var historyActions = new List<EditorAction>();

                    historyActions.Add(new EditorAction
                    {
                        Label = "🔍 לוג מפורט",
                        CssClass = "btn-secondary",
                        OnClick = (innerService) =>
                        {
                            var logParams = new Dictionary<string, object>
                            {
                                { "EntityName", "לוג מערכת - 01/01/2020" },
                                { "Properties", new Dictionary<string, string>
                                    {
                                        { "IP", "192.168.1.1" },
                                        { "User", "Admin" },
                                        { "Action", "Create" }
                                    }
                                },
                                // פופאפ קטן ללוג
                                { "PopupWidth", 400 },
                                { "PopupHeight", 280 }
                            };

                            innerService.Show(typeof(GenericEntityEditor), logParams, "לוג טכני");
                        }
                    });

                    var historyParams = new Dictionary<string, object>
                    {
                        { "EntityName", "היסטוריית מורה" },
                        { "Properties", new Dictionary<string, string> { { "תאריך יצירה", "01/01/2020" } } },
                        { "Actions", historyActions },
                        // פופאפ בינוני להיסטוריה
                        { "PopupWidth", 480 },
                        { "PopupHeight", 320 }
                    };

                    service.Show(typeof(GenericEntityEditor), historyParams, "היסטוריה");
                }
            });

            mainActions.Add(new EditorAction
            {
                Label = "🏫 שיוך כיתות",
                CssClass = "btn-warning",
                OnClick = (service) =>
                {
                    var classMoreActions = new List<EditorAction>();
                    classMoreActions.Add(new EditorAction
                    {
                        Label = "עוד מפרט חדש לכיתות בתוך מורים",
                        CssClass = "btn-warning",
                        OnClick = (innerService) =>
                        {
                            var innerClassParams = new Dictionary<string, object>
                            {
                                { "EntityName", "חלוקת כיתות" },
                                { "Properties", new Dictionary<string, string>
                                    {
                                        { "א1", "מלא" },
                                        { "ב1", "חלקי" },
                                        { "ג1", "ריק" }
                                    }
                                },
                                { "PopupWidth", 450 },
                                { "PopupHeight", 350 }
                            };

                            innerService.Show(typeof(GenericEntityEditor), innerClassParams, "טיפול");
                        }
                    });

                    var classParams = new Dictionary<string, object>
                    {
                        { "EntityName", "כיתות משויכות" },
                        { "Properties", new Dictionary<string, string> { { "כיתה א1", "פעיל" } } },
                        { "Actions", classMoreActions },
                        { "PopupWidth", 500 },
                        { "PopupHeight", 300 }
                    };

                    service.Show(typeof(GenericEntityEditor), classParams, "שיוך כיתות");
                }
            });

            return new Dictionary<string, object>
            {
                { "EntityName", "מורה" },
                { "Properties", teacherData },
                { "Actions", mainActions },
                // גודל ברירת מחדל לפופאפ הראשי
                { "PopupWidth", 550 },
                { "PopupHeight", 400 }
            };
        }
    }

    public class SubjectPanel : BasePanel
    {
        public override string Id => "subjects";
        public override string Title => "מקצועות";
        public override string Content => "רשימת המקצועות...";
        public override string Icon => "📚";
        public override Type? PopupComponentType => typeof(GenericEntityEditor);

        public override Dictionary<string, object> GetPopupParameters()
        {
            var actions = new List<EditorAction>();

            actions.Add(new EditorAction
            {
                Label = "📘 סילבוס",
                CssClass = "btn-info",
                OnClick = (service) =>
                {
                    var syllabusParams = new Dictionary<string, object>
                    {
                        { "EntityName", "סילבוס אנגלית" },
                        { "Properties", new Dictionary<string, string> { { "נושא 1", "דקדוק" }, { "נושא 2", "אוצר מילים" } } },
                        { "PopupWidth", 600 },
                        { "PopupHeight", 400 }
                    };

                    service.Show(typeof(GenericEntityEditor), syllabusParams, "סילבוס");
                }
            });

            return new Dictionary<string, object>
            {
                { "EntityName", "מקצוע" },
                { "Properties", new Dictionary<string, string> { { "שם", "אנגלית" } } },
                { "Actions", actions },
                { "PopupWidth", 450 }
                // בלי PopupHeight = גובה דינמי
            };
        }
    }

    public class ClassPanel : BasePanel
    {
        public override string Id => "classes";
        public override string Title => "כיתות";
        public override string Icon => "🏫";
        public override Type? PopupComponentType => typeof(GenericEntityEditor);

        private List<ClassModel> _allClassRooms = new()
        {
            new ClassModel {Id = 15,Name = "א1", Hours = 122 , Teaching = 56 , HoursOfClass = 3,  Balance = 0, HoursOfTeacher = 2 },
            new ClassModel {Id = 14,Name = "ב1", Hours = 45 , Teaching = 45 , HoursOfClass = 45, Balance = 8, HoursOfTeacher = 3},
            new ClassModel {Id = 13,Name = "ג3", Hours = 4 , Teaching = 2 , HoursOfClass =23,  Balance = 45, HoursOfTeacher = 5},
            new ClassModel {Id = 12,Name = "ד2", Hours = 0 , Teaching = 31 , HoursOfClass =1,   Balance = 44, HoursOfTeacher = 13}
        };

        private Dictionary<string, string> _columns = new()
        {
            { "Name", "כיתה" },
            { "Hours", "שעות" },
            { "Teaching", "הוראה" },
            { "HoursOfClass", "ש.כיתה" },
            { "Balance", "נותר" },
            { "HoursOfTeacher", "ש.מורה" }
        };

        public override string Content => HtmlTableGenerator.GenerateTable(Id, _allClassRooms, _columns);

        public override string PerformSearch(string query)
        {
            if (string.IsNullOrWhiteSpace(query))
                return HtmlTableGenerator.GenerateTable(Id, _allClassRooms, _columns);

            var filtered = _allClassRooms.Where(t =>
                t.Name.Contains(query)
            ).ToList();

            return HtmlTableGenerator.GenerateTable(Id, filtered, _columns);
        }

        public override void OnRowClick(string itemId, PopupService popupService)
        {
            var id = int.Parse(itemId);
            var classRooms = _allClassRooms.FirstOrDefault(t => t.Id == id);

            if (classRooms != null)
            {
                var props = new Dictionary<string, string>
                {
                    { "כיתה", classRooms.Name },
                    { "שעות", classRooms.Hours.ToString() },
                    { "הוראה", classRooms.Teaching.ToString()},
                    { "ש.כיתה", classRooms.HoursOfClass.ToString() },
                    { "יתרה", classRooms.Balance.ToString() },
                    { "ש.מורה", classRooms.HoursOfTeacher.ToString() }
                };

                var parameters = new Dictionary<string, object>
                {
                    { "EntityName", "עריכת כיתה" },
                    { "Properties", props },
                    { "PopupWidth", 600 },
                    { "PopupHeight", 480 }
                };

                popupService.Show(typeof(GenericEntityEditor), parameters, $"עריכת {classRooms.Name}");
            }
        }

        public override Dictionary<string, object> GetPopupParameters()
        {
            var classData = new Dictionary<string, string>
            {
                { "שכבה", "יא" },
                { "מספר כיתה", "3" },
                { "מחנך", "שרה כהן" },
                { "מספר תלמידים", "32" }
            };

            return new Dictionary<string, object>
            {
                { "EntityName", "כיתה" },
                { "Properties", classData },
                { "PopupWidth", 500 },
                { "PopupHeight", 380 }
            };
        }
    }

    public class RoomPanel : BasePanel
    {
        public override string Id => "rooms";
        public override string Title => "חדרים";
        public override string Content => "רשימת החדרים...";
        public override string Icon => "🚪";
        public override Type? PopupComponentType => typeof(GenericEntityEditor);

        public override Dictionary<string, object> GetPopupParameters()
        {
            return new Dictionary<string, object>
            {
                { "EntityName", "חדר" },
                { "Properties", new Dictionary<string, string> { { "מספר", "101" } } },
                { "PopupWidth", 350 },
                { "PopupHeight", 200 }
            };
        }
    }

    public class SchedulePanel : BasePanel
    {
        public override string Id => "schedule";
        public override string Title => "גיליון";
        public override string Content => "זהו גיליון המערכת";
        public override string Icon => "📅";
        public override bool IsBottomPanel => true;
        public override Type? PopupComponentType => typeof(GenericEntityEditor);

        public override Dictionary<string, object> GetPopupParameters()
        {
            var scheduleData = new Dictionary<string, string>
            {
                { "ראשון", "11" },
                { "שני", "31" },
                { "שלישי", "12" },
                { "רביעי", "10" },
                { "חמישי", "9" }
            };

            return new Dictionary<string, object>
            {
                { "EntityName", "יומן" },
                { "Properties", scheduleData },
                { "PopupWidth", 1000 },
                { "PopupHeight", 720 }
            };
        }
    }
}