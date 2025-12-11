using TimeTable.TestModels;
using TimeTable.UI.Interfaces;

namespace TimeTable.Core.Factories
{
    public class PanelFactory
    {
        public IPanel? CreatePanel(string tag)
        {
            return tag switch
            {
                "Teachers" => new TeacherPanel(),
                "Subjects" => new SubjectPanel(),
                "Classes" => new ClassPanel(),
                "Rooms" => new RoomPanel(),
                "Schedule" => new SchedulePanel(),
                _ => null
            };
        }
    }
}