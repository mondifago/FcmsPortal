using FcmsPortal.Enums;

namespace FcmsPortal.Constants
{
    public static class FcmsConstants
    {
        // Academic Period
        public const int SEMESTER_1_ENDMONTH = 12;
        public const int SEMESTER_2_ENDMONTH = 3;
        public const int SEMESTER_3_ENDMONTH = 7;

        public const int SEMESTER_1_STARTMONTH = 9;
        public const int SEMESTER_2_STARTMONTH = 1;
        public const int SEMESTER_3_STARTMONTH = 4;

        public const int SEMESTER_1_STARTDAY = 14;
        public const int SEMESTER_2_STARTDAY = 11;
        public const int SEMESTER_3_STARTDAY = 19;

        public const int SEMESTER_1_ENDDAY = 18;
        public const int SEMESTER_2_ENDDAY = 25;
        public const int SEMESTER_3_ENDDAY = 23;
        public const int NUMBER_OF_SEMESTERS = 3;
        public const int SELECTABLE_ACADEMIC_YEARS = 3;
        // File Size
        public const int BYTES_IN_KILOBYTE = 1024;
        public const int KILOBYTES_IN_MEGABYTE = 1024;
        public const int MAX_FILE_SIZE_MB = 5;
        public const int DAYS_IN_YEAR = 365;
        public const long MAX_FILE_SIZE = MAX_FILE_SIZE_MB * BYTES_IN_KILOBYTE * KILOBYTES_IN_MEGABYTE;
        public const double BYTES_IN_MEGABYTE = BYTES_IN_KILOBYTE * KILOBYTES_IN_MEGABYTE;
        public const int MAX_FILE_UPLOAD_COUNT = 10;

        // Grades
        public const int GRADE_ROUNDING_DIGIT = 2;
        public const double TOTAL_SCORE = 100.0;
        public const double A_GRADE_MIN = 70.0;
        public const double B_GRADE_MIN = 60.0;
        public const double C_GRADE_MIN = 50.0;
        public const double D_GRADE_MIN = 40.0;
        public const double E_GRADE_MIN = 30.0;
        public const double PASSING_GRADE = 40.0;
        public const double DEFAULT_HOMEWORK_WEIGHT = 20.0;
        public const double DEFAULT_QUIZ_WEIGHT = 20.0;
        public const double DEFAULT_EXAM_WEIGHT = 60.0;
        public const int FIRST_PLACE = 1;
        public const int SECOND_PLACE = 2;
        public const int THIRD_PLACE = 3;

        // Calendar 
        public const int DAYS_IN_WEEK = 7;
        public const int SCHOOL_DAYS_IN_WEEK = 5;
        public const int MAX_WEEKS_IN_MONTH_VIEW = 6;
        public const int SCHOOL_DAY_START_HOUR = 7;
        public const int SCHOOL_DAY_END_HOUR = 19;
        public const int NOON_HOUR = 12;

        // Schedule Defaults
        public const int DEFAULT_CLASS_DURATION_MINUTES = 60;
        public const int DEFAULT_SCHEDULE_START_HOUR = 8;
        public const int DEFAULT_RECURRENCE_END_MONTHS = 3;

        //Grade Remark Thresholds
        public const double EXCELLENT_GRADE_MIN = 90.0;
        public const double VERY_GOOD_GRADE_MIN = 80.0;
        public const double GOOD_GRADE_MIN = 70.0;
        public const double AVERAGE_GRADE_MIN = 60.0;
        public const double FAIR_GRADE_MIN = 50.0;

        // Dashboard/Pagination Defaults
        public const int DEFAULT_DASHBOARD_LIST_COUNT = 3;
        public const int MAX_QUOTES_COUNT = 10;
        public const int MAX_ANNOUNCEMENTS_COUNT = 2;

        // Metrics
        public const double PERCENTAGE_MULTIPLIER = 100.0;
        public const double DEFAULT_COMPLETION_RATE = 0.0;

        // String Lengths
        public const int MAX_SESSION_REMARK_LENGTH = 1000;
        public const int MAX_DISCUSSION_COMMENT_LENGTH = 500;
        public const int MAX_ADJUSTMENT_REASON_LENGTH = 50;
        // Pagination
        public const int LIST_PAGE_SIZE = 10;
        public const int DISCUSSION_REPLY_PREVIEW_COUNT = 2;
        public const int DAYS_IN_MONTH = 30;

        // Authentication
        public const int AUTH_SESSION_HOURS = 1;

        // Role groups for page authorization
        public const string ROLES_PRINCIPAL_AND_UP = nameof(UserRole.Developer) + "," + nameof(UserRole.Principal);
        public const string ROLES_ADMIN_AND_UP = ROLES_PRINCIPAL_AND_UP + "," + nameof(UserRole.Admin);
        public const string ROLES_TEACHER_AND_UP = ROLES_ADMIN_AND_UP + "," + nameof(UserRole.Teacher);
        public const string ROLES_EMPLOYEES = ROLES_TEACHER_AND_UP + "," + nameof(UserRole.Staff);
        public const string ROLES_TEACHERS_AND_STUDENTS = ROLES_TEACHER_AND_UP + "," + nameof(UserRole.Student);
        public const string ROLES_ALL_EXCEPT_STAFF = ROLES_TEACHERS_AND_STUDENTS + "," + nameof(UserRole.Guardian);
        public const string ROLES_ALL = ROLES_EMPLOYEES + "," + nameof(UserRole.Student) + "," + nameof(UserRole.Guardian);

        // Validation
        public const string EMAIL_PATTERN = @"^[^@\s]+@[^@\s]+\.[^@\s]{2,}$";
        public const string PHONE_PATTERN = @"^\+?\d(?:[\s-]?\d){9,14}$";
        public const string WEBSITE_PATTERN = @"^[^@\s]+\.[^@\s]{2,}$";
        public const int MAX_PAYMENT_REFERENCE_LENGTH = 50;
        public const string PAYMENT_REFERENCE_PATTERN = @"^$|^[A-Za-z0-9][A-Za-z0-9\-/]{3,49}$";

        // Homework
        public const int MAX_HOMEWORK_TITLE_LENGTH = 50;
        public const int MAX_HOMEWORK_QUESTION_LENGTH = 2000;
        public const int MAX_HOMEWORK_ANSWER_LENGTH = 2000;
        public const int MAX_GRADE_REMARK_LENGTH = 50;
        public const int DEFAULT_HOMEWORK_DUE_DAYS = 7;
        public const int MIN_HOMEWORK_MAX_SCORE = 1;


        // Public Holidays (Nigeria)
        public static readonly (string Name, int Month, int Day)[] FIXED_PUBLIC_HOLIDAYS =
        {
            ("New Year's Day", 1, 1),
            ("Workers' Day", 5, 1),
            ("Children's Day", 5, 27),
            ("Democracy Day", 6, 12),
            ("Independence Day", 10, 1),
            ("Christmas Day", 12, 25),
            ("Boxing Day", 12, 26)
        };

        public static readonly (string Name, int DaysFromEaster)[] EASTER_PUBLIC_HOLIDAYS =
        {
            ("Good Friday", -2),
            ("Easter Monday", 1)
        };

        public static readonly (string Name, int HijriMonth, int HijriDay, int Days)[] MUSLIM_PUBLIC_HOLIDAYS =
        {
            ("Eid el-Fitr", 10, 1, 2),
            ("Eid el-Kabir", 12, 10, 2),
            ("Eid el-Maulud", 3, 12, 1)
        };
    }
}
