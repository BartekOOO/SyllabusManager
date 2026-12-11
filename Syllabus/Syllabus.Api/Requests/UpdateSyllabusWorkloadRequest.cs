using Syllabus.Api.Enums;

namespace Syllabus.Api.Requests
{
    public class UpdateSyllabusWorkloadRequest
    {
        public int SyllabusId { get; set; }
        public StudyMode StudyMode { get; set; }
        public string Activity { get; set; } = null!;
        public int Hours { get; set; }
    }
}