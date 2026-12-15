using Syllabus.Web.Enums;

namespace Syllabus.Web.Responses
{
    public class LearningOutcomeResponse
    {
        public int Id { get; set; }

        public int SyllabusId { get; set; }

        public string Symbol { get; set; } = string.Empty;

        public LearningOutcomeCategory Category { get; set; }

        public string Description { get; set; } = string.Empty;

        public string ProgramOutcomeCodes { get; set; } = string.Empty;

        public string? VerificationMethod { get; set; }
    }
}
