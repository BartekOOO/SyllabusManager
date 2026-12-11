
using Syllabus.Api.Enums;

namespace Syllabus.Api.Responses
{
    public class SyllabusClassResponse
    {
        public int Id { get; set; }

        public int SyllabusId { get; set; }

        public ClassType ClassType { get; set; }

        public StudyMode StudyMode { get; set; }

        public int Hours { get; set; }

        public string? Topics { get; set; }
    }
}
