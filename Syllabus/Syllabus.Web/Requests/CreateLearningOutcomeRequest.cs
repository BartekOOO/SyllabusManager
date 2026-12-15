using System.ComponentModel.DataAnnotations;
using Syllabus.Web.Enums;

namespace Syllabus.Web.Requests
{
    /// <summary>Dane potrzebne do dodania efektu uczenia się.</summary>
    public class CreateLearningOutcomeRequest
    {
        /// <summary>Identyfikator sylabusa.</summary>
        [Range(1, int.MaxValue, ErrorMessage = "Identyfikator sylabusa musi być większy od 0.")]
        public int SyllabusId { get; set; }
        /// <summary>Symbol efektu, np. W_01.</summary>
        [Required(ErrorMessage = "Podaj symbol efektu.")]
        [MaxLength(20, ErrorMessage = "Symbol może mieć maksymalnie 20 znaków.")]
        public string Symbol { get; set; } = string.Empty;
        /// <summary>Kategoria efektu uczenia się.</summary>
        public LearningOutcomeCategory Category { get; set; }
        /// <summary>Treść efektu uczenia się.</summary>
        [Required(ErrorMessage = "Podaj treść efektu.")]
        public string Description { get; set; } = string.Empty;
        /// <summary>Kody kierunkowych efektów uczenia się.</summary>
        [Required(ErrorMessage = "Podaj kody kierunkowych efektów.")]
        [MaxLength(200, ErrorMessage = "Kody mogą mieć maksymalnie 200 znaków.")]
        public string ProgramOutcomeCodes { get; set; } = string.Empty;
        /// <summary>Metody weryfikacji efektu.</summary>
        public string? VerificationMethod { get; set; }
    }
}
