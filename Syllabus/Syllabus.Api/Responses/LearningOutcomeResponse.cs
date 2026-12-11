
using Syllabus.Api.Enums;

namespace Syllabus.Api.Responses
{
    public class LearningOutcomeResponse
    {
        public int Id { get; set; }

        public int SyllabusId { get; set; }

        public string Symbol { get; set; } = null!;

        public LearningOutcomeCategory Category { get; set; }

        public string Description { get; set; } = null!;

        public string ProgramOutcomeCodes { get; set; } = null!;

        public string? VerificationMethod { get; set; }
    }
}
