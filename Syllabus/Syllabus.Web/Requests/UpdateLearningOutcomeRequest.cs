using System.ComponentModel.DataAnnotations;
using Syllabus.Web.Enums;

namespace Syllabus.Web.Requests
{
    public class UpdateLearningOutcomeRequest
    {
        [Range(1, int.MaxValue, ErrorMessage = "Identyfikator sylabusa musi być większy od 0.")]
        public int SyllabusId { get; set; }

        [Required(ErrorMessage = "Podaj symbol efektu.")]
        [MaxLength(20, ErrorMessage = "Symbol może mieć maksymalnie 20 znaków.")]
        public string Symbol { get; set; } = string.Empty;

        public LearningOutcomeCategory Category { get; set; }

        [Required(ErrorMessage = "Podaj treść efektu.")]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Podaj kody kierunkowych efektów.")]
        [MaxLength(200, ErrorMessage = "Kody mogą mieć maksymalnie 200 znaków.")]
        public string ProgramOutcomeCodes { get; set; } = string.Empty;

        public string? VerificationMethod { get; set; }
    }
}
