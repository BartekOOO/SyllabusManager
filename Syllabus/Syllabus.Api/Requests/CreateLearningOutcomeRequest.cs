
using System.ComponentModel.DataAnnotations;
using Syllabus.Api.Enums;

namespace Syllabus.Api.Requests
{
    public class CreateLearningOutcomeRequest
    {
        [Range(1, int.MaxValue, ErrorMessage = "Identyfikator sylabusa musi byæ wiêkszy od 0.")]
        public int SyllabusId { get; set; }

        [Required(ErrorMessage = "Symbol efektu uczenia siê jest wymagany.")]
        [MaxLength(20, ErrorMessage = "Symbol mo¿e mieæ maksymalnie 20 znaków.")]
        public string Symbol { get; set; } = null!;

        [Range(0, 2, ErrorMessage = "Nieprawid³owa kategoria efektu uczenia siê.")]
        public LearningOutcomeCategory Category { get; set; }

        [Required(ErrorMessage = "Treœæ efektu uczenia siê jest wymagana.")]
        public string Description { get; set; } = null!;

        [Required(ErrorMessage = "Kody efektów kierunkowych s¹ wymagane.")]
        [MaxLength(200, ErrorMessage = "Kody mog¹ mieæ maksymalnie 200 znaków.")]
        public string ProgramOutcomeCodes { get; set; } = null!;

        public string? VerificationMethod { get; set; }
    }
}
