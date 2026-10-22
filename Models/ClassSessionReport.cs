using FcmsPortal.Enums;

namespace FcmsPortal.Models
{
    public class ClassSessionReport
    {
        public int ClassSessionId { get; set; }

        public ClassLevel ClassLevel { get; set; }

        public Semester Semester { get; set; }

        public int SessionNumber { get; set; }

        public string Course { get; set; } = string.Empty;

        public string Topic { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public string TeacherRemarks { get; set; } = string.Empty;

        public string SubmittedBy { get; set; } = string.Empty;

        public DateTime TimeSubmitted { get; set; } = DateTime.Now;
    }
}
