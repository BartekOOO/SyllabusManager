using Syllabus.Web.Enums;

namespace Syllabus.Web.Responses
{
    /// <summary>Efekt uczenia się przypisany do sylabusa.</summary>
    public class LearningOutcomeResponse
    {
        /// <summary>Identyfikator efektu.</summary>
        public int Id { get; set; }
        /// <summary>Identyfikator sylabusa.</summary>
        public int SyllabusId { get; set; }
        /// <summary>Symbol efektu.</summary>
        public string Symbol { get; set; } = string.Empty;
        /// <summary>Kategoria efektu.</summary>
        public LearningOutcomeCategory Category { get; set; }
        /// <summary>Treść efektu.</summary>
        public string Description { get; set; } = string.Empty;
        /// <summary>Kody kierunkowych efektów.</summary>
        public string ProgramOutcomeCodes { get; set; } = string.Empty;
        /// <summary>Metody weryfikacji.</summary>
        public string? VerificationMethod { get; set; }
    }
}
