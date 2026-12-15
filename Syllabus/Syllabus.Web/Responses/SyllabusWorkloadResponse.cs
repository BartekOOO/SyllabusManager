using Syllabus.Web.Enums;

namespace Syllabus.Web.Responses
{
    public class SyllabusWorkloadResponse
    {
        public int Id { get; set; }

        public int SyllabusId { get; set; }

        public StudyMode StudyMode { get; set; }

        public string Activity { get; set; } = string.Empty;

        public int Hours { get; set; }
    }
}
