using TimeTable.UI.Controls.BaseTools;
using TimeTable.UI.Actions;

namespace TimeTable.UI.Actions
{
    public static class MainMenu
    {
        public static List<ToolStripItem> GetItems()
        {
            var items = new List<ToolStripItem>();

            // 1.
            var menuSettings = new ToolStripDropDownButton { Text = "הגדרות" };
            menuSettings.DropDownItems.Add(Actions.TableSetting);
            menuSettings.DropDownItems.Add(Actions.StudyYear);
            menuSettings.DropDownItems.Add(Actions.GlobalBlocks);
            menuSettings.DropDownItems.Add(Actions.Ringtones);
            menuSettings.DropDownItems.Add(Actions.HolidayAndFreedom);
            menuSettings.DropDownItems.Add(Actions.Colors);
            menuSettings.DropDownItems.Add(Actions.DeleteData);
            menuSettings.DropDownItems.Add(Actions.SettingStaff);
            menuSettings.DropDownItems.Add(Actions.Profiles);
            menuSettings.DropDownItems.Add(Actions.separator);
            menuSettings.DropDownItems.Add(Actions.SettingSave);
            menuSettings.DropDownItems.Add(Actions.separator); // reusable
            menuSettings.DropDownItems.Add(Actions.ModeBuild);
            menuSettings.DropDownItems.Add(Actions.ModeManage);

            // 2.
            var menuTools = new ToolStripDropDownButton { Text = "כלים" };
            menuTools.DropDownItems.Add(Actions.Teachers);
            menuTools.DropDownItems.Add(Actions.Subjects);
            menuTools.DropDownItems.Add(Actions.Classes);
            menuTools.DropDownItems.Add(Actions.Rooms);
            menuTools.DropDownItems.Add(Actions.StudySheet);
            menuTools.DropDownItems.Add(Actions.ConstraintsDistribution);
            menuTools.DropDownItems.Add(Actions.DifficultyLevels);
            menuTools.DropDownItems.Add(Actions.SearchConflicts);
            menuTools.DropDownItems.Add(Actions.ComplementaryTable);
            menuTools.DropDownItems.Add(Actions.WeeklySchedule);
            menuTools.DropDownItems.Add(Actions.DetailedDailyCross);
            menuTools.DropDownItems.Add(Actions.InvalidRecords);
            menuTools.DropDownItems.Add(Actions.separator);
            menuTools.DropDownItems.Add(Actions.TeacherConstraintsCross);
            menuTools.DropDownItems.Add(Actions.History);
            menuTools.DropDownItems.Add(Actions.DailyCross);
            menuTools.DropDownItems.Add(Actions.VerticalDailyCross);
            menuTools.DropDownItems.Add(Actions.DailyCrossByClass);
            menuTools.DropDownItems.Add(Actions.ClassesCrossByHour);

            // 3.
            var menuFlow = new ToolStripDropDownButton { Text = "שוטף" };
            menuFlow.DropDownItems.Add(Actions.TeachersSummary);
            menuFlow.DropDownItems.Add(Actions.ScheduleChangesSummary);
            menuFlow.DropDownItems.Add(Actions.ScheduleChangeTable);
            menuFlow.DropDownItems.Add(Actions.separator);
            menuFlow.DropDownItems.Add(Actions.ChangesByTeacher);
            menuFlow.DropDownItems.Add(Actions.ChangesByClass);
            menuFlow.DropDownItems.Add(Actions.DailyCrossByClassCompact);
            menuFlow.DropDownItems.Add(Actions.separator);
            menuFlow.DropDownItems.Add(Actions.EditAbsencesAndAdditions);
            menuFlow.DropDownItems.Add(Actions.EditExams);
            menuFlow.DropDownItems.Add(Actions.EditEvents);
            menuFlow.DropDownItems.Add(Actions.PaymentManagement);
            menuFlow.DropDownItems.Add(Actions.separator);
            menuFlow.DropDownItems.Add(Actions.DailyCrossByClassFlow);
            menuFlow.DropDownItems.Add(Actions.DailyCrossByTeacher);
            menuFlow.DropDownItems.Add(Actions.DailyCrossByRoom);
            menuFlow.DropDownItems.Add(Actions.Calendar);
            menuFlow.DropDownItems.Add(Actions.ExamPlanning);
            menuFlow.DropDownItems.Add(Actions.EventsAndExamsBoard);
            menuFlow.DropDownItems.Add(Actions.ExamsAndEventsCross);
            menuFlow.DropDownItems.Add(Actions.separator);
            menuFlow.DropDownItems.Add(Actions.TeacherDutyBoard);
            menuFlow.DropDownItems.Add(Actions.TransportationCalculation);
            menuFlow.DropDownItems.Add(Actions.PlanningAndExecution);
            menuFlow.DropDownItems.Add(Actions.Statistics);
            menuFlow.DropDownItems.Add(Actions.HoursUtilization);
            menuFlow.DropDownItems.Add(Actions.MeetingScheduling);
            menuFlow.DropDownItems.Add(Actions.ScheduleFixConflicts);
            menuFlow.DropDownItems.Add(Actions.ViewAttachedDocuments);
            menuFlow.DropDownItems.Add(Actions.AppRequests);
            menuFlow.DropDownItems.Add(Actions.separator);
            menuFlow.DropDownItems.Add(Actions.CurrentManagementSettings);

            // 4.
            var menuBot = new ToolStripDropDownButton { Text = "רובוט" };
            menuBot.DropDownItems.Add(Actions.RunBot);
            menuBot.DropDownItems.Add(Actions.Rules);

            //5
            var menuWindows = new ToolStripDropDownButton { Text = "חלונות" };
            menuWindows.DropDownItems.Add(Actions.Sheet);
            menuWindows.DropDownItems.Add(Actions.AbsencesAndAdditions);
            menuWindows.DropDownItems.Add(Actions.RoomsWindow);
            menuWindows.DropDownItems.Add(Actions.ClassesWindow);
            menuWindows.DropDownItems.Add(Actions.SubjectsWindow);
            menuWindows.DropDownItems.Add(Actions.TeachersWindow);
            menuWindows.DropDownItems.Add(Actions.separator);
            menuWindows.DropDownItems.Add(Actions.CloseAllWindows);
            menuWindows.DropDownItems.Add(Actions.OpenStandardCombination);

            //6
            var menuRep = new ToolStripDropDownButton { Text = "דוחות" };
            menuRep.DropDownItems.Add(Actions.Schedule);
            menuRep.DropDownItems.Add(Actions.CurrentFixes);

            //7
            var menuTable = new ToolStripDropDownButton { Text = "טבלאות" };
            menuTable.DropDownItems.Add(Actions.AdministrativeData);
            menuTable.DropDownItems.Add(Actions.TeacherHours);
            menuTable.DropDownItems.Add(Actions.SubjectHours);
            menuTable.DropDownItems.Add(Actions.SchoolHours);
            menuTable.DropDownItems.Add(Actions.HoursPlanning);
            menuTable.DropDownItems.Add(Actions.PositionsPlanning);
            menuTable.DropDownItems.Add(Actions.separator);
            menuTable.DropDownItems.Add(Actions.TeacherHoursByReform);
            menuTable.DropDownItems.Add(Actions.TeacherHoursExpanded);
            menuTable.DropDownItems.Add(Actions.ReformCalculator);
            menuTable.DropDownItems.Add(Actions.separator);
            menuTable.DropDownItems.Add(Actions.PayingFactors);
            menuTable.DropDownItems.Add(Actions.RewardReasons);
            menuTable.DropDownItems.Add(Actions.AbsenceReasons);
            menuTable.DropDownItems.Add(Actions.EventNames);
            menuTable.DropDownItems.Add(Actions.separator);
            menuTable.DropDownItems.Add(Actions.TeachersTable);
            menuTable.DropDownItems.Add(Actions.SubjectsTable);
            menuTable.DropDownItems.Add(Actions.ClassesTable);
            menuTable.DropDownItems.Add(Actions.RoomsTable);
            menuTable.DropDownItems.Add(Actions.Homerooms);
            menuTable.DropDownItems.Add(Actions.separator);

            // תת-תפריט טבלאות
            var subMenuTable = new ToolStripDropDownButton { Text = "עריכת סדר רשומות" };
            subMenuTable.DropDownItems.Add(Actions.EditTeachersOrder);
            subMenuTable.DropDownItems.Add(Actions.EditSubjectsOrder);
            subMenuTable.DropDownItems.Add(Actions.EditClassesOrder);
            subMenuTable.DropDownItems.Add(Actions.EditRoomsOrder);
            subMenuTable.DropDownItems.Add(Actions.EditAbsenceReasonsOrder);
            subMenuTable.DropDownItems.Add(Actions.separator);
            subMenuTable.DropDownItems.Add(Actions.SortSheetBySubject);
            subMenuTable.DropDownItems.Add(Actions.SortSheetByClass);
            subMenuTable.DropDownItems.Add(Actions.SortSheetByTeacher);
            menuTable.DropDownItems.Add(subMenuTable);

            //8
            var menuMNBS = new ToolStripDropDownButton { Text = "מנב''ס" };
            menuMNBS.DropDownItems.Add(Actions.ImportDataFromMOE);
            menuMNBS.DropDownItems.Add(Actions.ExportGroupsToMOE);

            //9
            var menuInternet = new ToolStripDropDownButton { Text = "אינטרנט" };
            menuInternet.DropDownItems.Add(Actions.ExportSchedulesToWebsite);
            menuInternet.DropDownItems.Add(Actions.ExportSchedulesToMashovNet);
            menuInternet.DropDownItems.Add(Actions.separator);
            menuInternet.DropDownItems.Add(Actions.SendScheduleChanges);
            menuInternet.DropDownItems.Add(Actions.SendWeeklyChangesSchedule);
            menuInternet.DropDownItems.Add(Actions.SendTeacherSchedules);
            menuInternet.DropDownItems.Add(Actions.SendClassSchedulesToHomerooms);
            menuInternet.DropDownItems.Add(Actions.SendEmail);
            menuInternet.DropDownItems.Add(Actions.ScreenMessages);
            menuInternet.DropDownItems.Add(Actions.ViewSentEmails);
            menuInternet.DropDownItems.Add(Actions.separator);
            menuInternet.DropDownItems.Add(Actions.SendSMSMessages);
            menuInternet.DropDownItems.Add(Actions.ViewSentSMS);
            menuInternet.DropDownItems.Add(Actions.separator);
            menuInternet.DropDownItems.Add(Actions.LoginToMashovNet);
            menuInternet.DropDownItems.Add(Actions.CommunicationSettings);
            menuInternet.DropDownItems.Add(Actions.EmailSettings);
            menuInternet.DropDownItems.Add(Actions.MessageCompositionSettings);
            menuInternet.DropDownItems.Add(Actions.DistributionRecords);
            menuInternet.DropDownItems.Add(Actions.WebsiteAndScreenSettings);
            menuInternet.DropDownItems.Add(Actions.AppSettings);
            menuInternet.DropDownItems.Add(Actions.SendAppCode);
            menuInternet.DropDownItems.Add(Actions.RingtonesSettings);
            menuInternet.DropDownItems.Add(Actions.SelfRegistrationWebsiteSettings);

            //10
            var menuDarca = new ToolStripDropDownButton { Text = "דרכא" };
            menuDarca.DropDownItems.Add(Actions.ImportAbsenceReasons);

            //11
            var menuMlm = new ToolStripDropDownButton { Text = "מל''מ" };
            menuMlm.DropDownItems.Add(Actions.CheckAndFixData);
            menuMlm.DropDownItems.Add(Actions.ExportDataToMalam);

            //12
            var menuBackup = new ToolStripDropDownButton { Text = "גיבוי" };
            menuBackup.DropDownItems.Add(Actions.PerformBackup);
            menuBackup.DropDownItems.Add(Actions.BackupList);
            menuBackup.DropDownItems.Add(Actions.separator);
            menuBackup.DropDownItems.Add(Actions.AutoSave);
            menuBackup.DropDownItems.Add(Actions.ScheduleSnapshots);

            //13
            var menuHelp = new ToolStripDropDownButton { Text = "עזרה" };
            menuHelp.DropDownItems.Add(Actions.SupportWebsite);
            menuHelp.DropDownItems.Add(Actions.ScheduleWiki);
            menuHelp.DropDownItems.Add(Actions.WhatsAppSupport);
            menuHelp.DropDownItems.Add(Actions.YouTubeChannel);
            menuHelp.DropDownItems.Add(Actions.Shortcuts);
            menuHelp.DropDownItems.Add(Actions.separator);
            menuHelp.DropDownItems.Add(Actions.MashovAndManbs);
            menuHelp.DropDownItems.Add(Actions.separator);
            menuHelp.DropDownItems.Add(Actions.RemoteSupport);
            menuHelp.DropDownItems.Add(Actions.OpenTicket);

            //14
            var menuAbout = new ToolStripDropDownButton { Text = "אודות" };
            menuAbout.DropDownItems.Add(Actions.AboutSystem);
            menuAbout.DropDownItems.Add(Actions.SoftwareUpdate);
            menuAbout.DropDownItems.Add(Actions.UpdateDetails);
            menuAbout.DropDownItems.Add(Actions.separator);
            menuAbout.DropDownItems.Add(Actions.ManagementSystem);


            items.Add(menuSettings);
            items.Add(menuTools);
            items.Add(menuFlow);
            items.Add(menuBot);
            items.Add(menuWindows);
            items.Add(menuRep);
            items.Add(menuTable);
            items.Add(menuMNBS);
            items.Add(menuInternet);
            items.Add(menuDarca);
            items.Add(menuMlm);
            items.Add(menuBackup);
            items.Add(menuHelp);
            items.Add(menuAbout);

            return items;
        }
    }
}