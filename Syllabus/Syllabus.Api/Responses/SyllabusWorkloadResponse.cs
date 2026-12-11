using Syllabus.Api.Enums;

namespace Syllabus.Api.Responses
{
    public class SyllabusWorkloadResponse
    {
        public int Id { get; set; }
        public int SyllabusId { get; set; }
        public StudyMode StudyMode { get; set; }
        public string Activity { get; set; } = null!;
        public int Hours { get; set; }
    }
}