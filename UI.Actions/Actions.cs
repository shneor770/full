using TimeTable.UI.Controls.BaseTools;

namespace TimeTable.UI.Actions
{
    public class Actions
    {
        //1
        public static readonly ToolStripItem TableSetting = new ToolStripButton
        {
            Text = "טבלת שעות",
            ImageUrl = Resources.Icons.AddFile,
        };

        public static readonly ToolStripItem StudyYear = new ToolStripButton
        {
            Text = "שנת לימוד",
            ImageUrl = Resources.Icons.AddFile
        };

        public static readonly ToolStripItem GlobalBlocks = new ToolStripButton
        {
            Text = "חסמים כללים"
        };

        public static readonly ToolStripItem Ringtones = new ToolStripButton
        {
            Text = "לוח צלצולים"
        };

        public static readonly ToolStripItem HolidayAndFreedom = new ToolStripButton
        {
            Text = "חגים וחופשות"
        };

        public static readonly ToolStripItem Colors = new ToolStripButton
        {
            Text = "צבעים"
        };

        public static readonly ToolStripItem DeleteData = new ToolStripButton
        {
            Text = "מחיקת נתונים"
        };

        public static readonly ToolStripItem SettingStaff = new ToolStripButton
        {
            Text = "הגדרות שונות"
        };

        public static readonly ToolStripItem Profiles = new ToolStripButton
        {
            Text = "פרופילים"
        };

        public static readonly ToolStripItem SettingSave = new ToolStripButton
        {
            Text = "הגדרות של שמירות מערכת"
        };

        public static readonly ToolStripItem ModeBuild = new ToolStripButton
        {
            Text = "מצב בניית מערכת"
        };

        public static readonly ToolStripItem ModeManage = new ToolStripButton
        {
            Text = "מצב ניהול שוטף"
        };

        public static readonly ToolStripItem separator = new ToolStripSeparator {};


        //2
        public static readonly ToolStripItem Teachers = new ToolStripButton
        {
            Text = "מורים",
            Enabled = false
        };

        public static readonly ToolStripItem Subjects = new ToolStripButton
        {
            Text = "מקצועות"
        };

        public static readonly ToolStripItem Classes = new ToolStripButton
        {
            Text = "כיתות"
        };

        public static readonly ToolStripItem Rooms = new ToolStripButton
        {
            Text = "חדרים"
        };

        public static readonly ToolStripItem StudySheet = new ToolStripButton
        {
            Text = "גליון לימודים"
        };

        public static readonly ToolStripItem ConstraintsDistribution = new ToolStripButton
        {
            Text = "התפלגות חסמים"
        };

        public static readonly ToolStripItem DifficultyLevels = new ToolStripButton
        {
            Text = "רמות קושי"
        };

        public static readonly ToolStripItem SearchConflicts = new ToolStripButton
        {
            Text = "חיפוש התנגשויות"
        };

        public static readonly ToolStripItem ComplementaryTable = new ToolStripButton
        {
            Text = "טבלה משלימה"
        };

        public static readonly ToolStripItem WeeklySchedule = new ToolStripButton
        {
            Text = "מערכת שעות שבועית"
        };

        public static readonly ToolStripItem DetailedDailyCross = new ToolStripButton
        {
            Text = "חתך ימי מפורט"
        };

        public static readonly ToolStripItem InvalidRecords = new ToolStripButton
        {
            Text = "רשומות שגויות"
        };

        public static readonly ToolStripItem TeacherConstraintsCross = new ToolStripButton
        {
            Text = "חתך חסמים של מורה"
        };

        public static readonly ToolStripItem History = new ToolStripButton
        {
            Text = "היסטוריה"
        };

        public static readonly ToolStripItem DailyCross = new ToolStripButton
        {
            Text = "חתך יומי"
        };

        public static readonly ToolStripItem VerticalDailyCross = new ToolStripButton
        {
            Text = "חתך יומי אנכי"
        };

        public static readonly ToolStripItem DailyCrossByClass = new ToolStripButton
        {
            Text = "חתך יומי לפי כיתה"
        };

        public static readonly ToolStripItem ClassesCrossByHour = new ToolStripButton
        {
            Text = "חתך כיתות לפי שעה"
        };

        //3
        public static readonly ToolStripItem TeachersSummary = new ToolStripButton
        {
            Text = "תקציר מורים"
        };

        public static readonly ToolStripItem ScheduleChangesSummary = new ToolStripButton
        {
            Text = "תקציר שינויי מערכת"
        };

        public static readonly ToolStripItem ScheduleChangeTable = new ToolStripButton
        {
            Text = "טבלת שינוי מערכת"
        };

        public static readonly ToolStripItem ChangesByTeacher = new ToolStripButton
        {
            Text = "תקציר שינוים לפי מורה"
        };

        public static readonly ToolStripItem ChangesByClass = new ToolStripButton
        {
            Text = "תקציר שינוים לפי כיתה"
        };

        public static readonly ToolStripItem DailyCrossByClassCompact = new ToolStripButton
        {
            Text = "חתך יומי לפי כיתה (מצומצם)"
        };

        public static readonly ToolStripItem EditAbsencesAndAdditions = new ToolStripButton
        {
            Text = "עריכה של העדרויות ותוספות"
        };

        public static readonly ToolStripItem EditExams = new ToolStripButton
        {
            Text = "עריכה של מבחנים"
        };

        public static readonly ToolStripItem EditEvents = new ToolStripButton
        {
            Text = "עריכה של אירועים"
        };

        public static readonly ToolStripItem PaymentManagement = new ToolStripButton
        {
            Text = "ניהול תשלומים"
        };

        public static readonly ToolStripItem DailyCrossByClassFlow = new ToolStripButton
        {
            Text = "חתך יומי לפי כיתה"
        };

        public static readonly ToolStripItem DailyCrossByTeacher = new ToolStripButton
        {
            Text = "חתך יומי לפי מורה"
        };

        public static readonly ToolStripItem DailyCrossByRoom = new ToolStripButton
        {
            Text = "חתך יומי לפי חדר"
        };

        public static readonly ToolStripItem Calendar = new ToolStripButton
        {
            Text = "לוח שנה"
        };

        public static readonly ToolStripItem ExamPlanning = new ToolStripButton
        {
            Text = "תכנון מבחנים"
        };

        public static readonly ToolStripItem EventsAndExamsBoard = new ToolStripButton
        {
            Text = "לוח אירועים ומבחנים"
        };

        public static readonly ToolStripItem ExamsAndEventsCross = new ToolStripButton
        {
            Text = "חתך מבחנים ואירועים"
        };


        public static readonly ToolStripItem TeacherDutyBoard = new ToolStripButton
        {
            Text = "לוח תורנויות מורה"
        };

        public static readonly ToolStripItem TransportationCalculation = new ToolStripButton
        {
            Text = "חישוב הסעות"
        };

        public static readonly ToolStripItem PlanningAndExecution = new ToolStripButton
        {
            Text = "תכנון וביצוע"
        };

        public static readonly ToolStripItem Statistics = new ToolStripButton
        {
            Text = "סטטיסטיקה"
        };

        public static readonly ToolStripItem HoursUtilization = new ToolStripButton
        {
            Text = "מיצוי שעות"
        };

        public static readonly ToolStripItem MeetingScheduling = new ToolStripButton
        {
            Text = "תאום פגישה"
        };

        public static readonly ToolStripItem ScheduleFixConflicts = new ToolStripButton
        {
            Text = "התנגשויות תיקוני מערכת"
        };

        public static readonly ToolStripItem ViewAttachedDocuments = new ToolStripButton
        {
            Text = "צפייה במסמכים מצורפים"
        };

        public static readonly ToolStripItem AppRequests = new ToolStripButton
        {
            Text = "פניות מאפליקציה"
        };

        public static readonly ToolStripItem CurrentManagementSettings = new ToolStripButton
        {
            Text = "הגדרות ניהול שוטף"
        };


        //4
        public static readonly ToolStripItem RunBot = new ToolStripButton
        {
            Text = "הרץ רובוט"
        };

        public static readonly ToolStripItem Rules = new ToolStripButton
        {
            Text = "חוקים"
        };

        //5
        public static readonly ToolStripItem Sheet = new ToolStripButton
        {
            Text = "גליון"
        };

        public static readonly ToolStripItem AbsencesAndAdditions = new ToolStripButton
        {
            Text = "העדרויות ותוספות"
        };

        public static readonly ToolStripItem RoomsWindow = new ToolStripButton
        {
            Text = "חדרים"
        };

        public static readonly ToolStripItem ClassesWindow = new ToolStripButton
        {
            Text = "כיתות"
        };

        public static readonly ToolStripItem SubjectsWindow = new ToolStripButton
        {
            Text = "מקצועות"
        };

        public static readonly ToolStripItem TeachersWindow = new ToolStripButton
        {
            Text = "מורים"
        };

        public static readonly ToolStripItem CloseAllWindows = new ToolStripButton
        {
            Text = "סגור כל חלונות"
        };

        public static readonly ToolStripItem OpenStandardCombination = new ToolStripButton
        {
            Text = "פתח צירוף סטנדרטי"
        };

        //6
        public static readonly ToolStripItem Schedule = new ToolStripButton
        {
            Text = "מערכת שעות"
        };

        public static readonly ToolStripItem CurrentFixes = new ToolStripButton
        {
            Text = "תיקונים שוטפים"
        };

        //7
        public static readonly ToolStripItem AdministrativeData = new ToolStripButton
        {
            Text = "נתונים מנהלתיים"
        };

        public static readonly ToolStripItem TeacherHours = new ToolStripButton
        {
            Text = "שעות מורה"
        };

        public static readonly ToolStripItem SubjectHours = new ToolStripButton
        {
            Text = "שעות מקצוע"
        };

        public static readonly ToolStripItem SchoolHours = new ToolStripButton
        {
            Text = "שעות בית ספר"
        };

        public static readonly ToolStripItem HoursPlanning = new ToolStripButton
        {
            Text = "תכנון שעות"
        };

        public static readonly ToolStripItem PositionsPlanning = new ToolStripButton
        {
            Text = "תכנון משרות"
        };

        public static readonly ToolStripItem TeacherHoursByReform = new ToolStripButton
        {
            Text = "שעות מורה לפי רפורמה"
        };

        public static readonly ToolStripItem TeacherHoursExpanded = new ToolStripButton
        {
            Text = "שעות מורה מורחב"
        };

        public static readonly ToolStripItem ReformCalculator = new ToolStripButton
        {
            Text = "מחשבון רפורמה"
        };

        public static readonly ToolStripItem PayingFactors = new ToolStripButton
        {
            Text = "גורמים משלמים"
        };

        public static readonly ToolStripItem RewardReasons = new ToolStripButton
        {
            Text = "סיבות גמול"
        };

        public static readonly ToolStripItem AbsenceReasons = new ToolStripButton
        {
            Text = "סיבות העדרות"
        };

        public static readonly ToolStripItem EventNames = new ToolStripButton
        {
            Text = "שמות אירועים"
        };

        public static readonly ToolStripItem TeachersTable = new ToolStripButton
        {
            Text = "מורים"
        };

        public static readonly ToolStripItem SubjectsTable = new ToolStripButton
        {
            Text = "מקצועות"
        };

        public static readonly ToolStripItem ClassesTable = new ToolStripButton
        {
            Text = "כיתות"
        };

        public static readonly ToolStripItem RoomsTable = new ToolStripButton
        {
            Text = "חדרים"
        };

        public static readonly ToolStripItem Homerooms = new ToolStripButton
        {
            Text = "מחנכים"
        };

        // פריטים לתת-תפריט
        public static readonly ToolStripItem EditTeachersOrder = new ToolStripButton
        {
            Text = "מורים"
        };

        public static readonly ToolStripItem EditSubjectsOrder = new ToolStripButton
        {
            Text = "מקצועות"
        };

        public static readonly ToolStripItem EditClassesOrder = new ToolStripButton
        {
            Text = "כיתות"
        };

        public static readonly ToolStripItem EditRoomsOrder = new ToolStripButton
        {
            Text = "חדרים"
        };

        public static readonly ToolStripItem EditAbsenceReasonsOrder = new ToolStripButton
        {
            Text = "סיבות העדרות"
        };

        public static readonly ToolStripItem SortSheetBySubject = new ToolStripButton
        {
            Text = "מיין גיליון לפי מקצוע"
        };

        public static readonly ToolStripItem SortSheetByClass = new ToolStripButton
        {
            Text = "מיין גיליון לפי כיתה"
        };

        public static readonly ToolStripItem SortSheetByTeacher = new ToolStripButton
        {
            Text = "מיין גיליון לפי מורה"
        };

        //8
        public static readonly ToolStripItem ImportDataFromMOE = new ToolStripButton
        {
            Text = "יבוא נתונים ממשרד החינוך"
        };

        public static readonly ToolStripItem ExportGroupsToMOE = new ToolStripButton
        {
            Text = "יצוא קבוצות למשרד החינוך"
        };

        //9
        public static readonly ToolStripItem ExportSchedulesToWebsite = new ToolStripButton
        {
            Text = "יצוא מערכות לאתר"
        };

        public static readonly ToolStripItem ExportSchedulesToMashovNet = new ToolStripButton
        {
            Text = "יצוא מערכות למשו\"ב"
        };

        public static readonly ToolStripItem SendScheduleChanges = new ToolStripButton
        {
            Text = "שליחת שינויי מערכת"
        };

        public static readonly ToolStripItem SendWeeklyChangesSchedule = new ToolStripButton
        {
            Text = "שליחת מערכת שינויים שבועית"
        };

        public static readonly ToolStripItem SendTeacherSchedules = new ToolStripButton
        {
            Text = "שליחת מערכות מורה"
        };

        public static readonly ToolStripItem SendClassSchedulesToHomerooms = new ToolStripButton
        {
            Text = "שליחת מערכות כיתות למחנכים"
        };

        public static readonly ToolStripItem SendEmail = new ToolStripButton
        {
            Text = "שליחת דואר"
        };

        public static readonly ToolStripItem ScreenMessages = new ToolStripButton
        {
            Text = "הודעות מסך"
        };

        public static readonly ToolStripItem ViewSentEmails = new ToolStripButton
        {
            Text = "צפיה בדואר נשלח"
        };

        public static readonly ToolStripItem SendSMSMessages = new ToolStripButton
        {
            Text = "שליחת הודעות SMS"
        };

        public static readonly ToolStripItem ViewSentSMS = new ToolStripButton
        {
            Text = "צפיה בהודעות SMS שנשלחו"
        };

        public static readonly ToolStripItem LoginToMashovNet = new ToolStripButton
        {
            Text = "כניסה למשו\"ב"
        };

        public static readonly ToolStripItem CommunicationSettings = new ToolStripButton
        {
            Text = "הגדרות תקשורת"
        };

        public static readonly ToolStripItem EmailSettings = new ToolStripButton
        {
            Text = "הגדרות דואר אלקטרוני"
        };

        public static readonly ToolStripItem MessageCompositionSettings = new ToolStripButton
        {
            Text = "הגדרות ניסוח הודעות"
        };

        public static readonly ToolStripItem DistributionRecords = new ToolStripButton
        {
            Text = "רשומות תפוצה"
        };

        public static readonly ToolStripItem WebsiteAndScreenSettings = new ToolStripButton
        {
            Text = "הגדרות אתר ומסך"
        };

        public static readonly ToolStripItem AppSettings = new ToolStripButton
        {
            Text = "הגדרות אפליקציה"
        };

        public static readonly ToolStripItem SendAppCode = new ToolStripButton
        {
            Text = "שליחת קוד אפליקציה"
        };

        public static readonly ToolStripItem RingtonesSettings = new ToolStripButton
        {
            Text = "הגדרות צלצולים"
        };

        public static readonly ToolStripItem SelfRegistrationWebsiteSettings = new ToolStripButton
        {
            Text = "הגדרות אתר הרשמה עצמית"
        };

        //10
        public static readonly ToolStripItem ImportAbsenceReasons = new ToolStripButton
        {
            Text = "יבוא סיבות היעדרות"
        };

        //11
        public static readonly ToolStripItem CheckAndFixData = new ToolStripButton
        {
            Text = "בדיקה ותיקון נתונים"
        };

        public static readonly ToolStripItem ExportDataToMalam = new ToolStripButton
        {
            Text = "יצוא נתונים למל\"ם"
        };

        //12
        public static readonly ToolStripItem PerformBackup = new ToolStripButton
        {
            Text = "בצע גיבוי"
        };

        public static readonly ToolStripItem BackupList = new ToolStripButton
        {
            Text = "רשימת גיבויים"
        };

        public static readonly ToolStripItem AutoSave = new ToolStripButton
        {
            Text = "שמירה אוטומטית"
        };

        public static readonly ToolStripItem ScheduleSnapshots = new ToolStripButton
        {
            Text = "צילומי מערכת שעות"
        };

        //13
        public static readonly ToolStripItem SupportWebsite = new ToolStripButton
        {
            Text = "אתר תמיכה"
        };

        public static readonly ToolStripItem ScheduleWiki = new ToolStripButton
        {
            Text = "ויקי מערכת שעות"
        };

        public static readonly ToolStripItem WhatsAppSupport = new ToolStripButton
        {
            Text = "שירות לקוחות ב-WhatsApp"
        };

        public static readonly ToolStripItem YouTubeChannel = new ToolStripButton
        {
            Text = "ערוץ יוטיוב"
        };

        public static readonly ToolStripItem Shortcuts = new ToolStripButton
        {
            Text = "קיצורי דרך"
        };

        public static readonly ToolStripItem MashovAndManbs = new ToolStripButton
        {
            Text = "משו\"ב ומנב\"ס"
        };

        public static readonly ToolStripItem RemoteSupport = new ToolStripButton
        {
            Text = "תמיכה מרחוק"
        };

        public static readonly ToolStripItem OpenTicket = new ToolStripButton
        {
            Text = "פתיחת קריאה"
        };

        //14
        public static readonly ToolStripItem AboutSystem = new ToolStripButton
        {
            Text = "אודות מערכת"
        };

        public static readonly ToolStripItem SoftwareUpdate = new ToolStripButton
        {
            Text = "עדכון תוכנה"
        };

        public static readonly ToolStripItem UpdateDetails = new ToolStripButton
        {
            Text = "עדכון פרטים"
        };

        public static readonly ToolStripItem ManagementSystem = new ToolStripButton
        {
            Text = "מערכת ניהול"
        };
    }
}