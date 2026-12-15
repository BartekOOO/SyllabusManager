using System.ComponentModel.DataAnnotations;
using Syllabus.Web.Enums;

namespace Syllabus.Web.Requests
{
    public class UpdateSyllabusRequest
    {
        [Range(1, int.MaxValue, ErrorMessage = "Wybierz przedmiot.")]
        public int SubjectId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Wybierz kierunek studiów.")]
        public int FieldOfStudyId { get; set; }

        [Required(ErrorMessage = "Podaj jednostkę organizacyjną.")]
        [MaxLength(200, ErrorMessage = "Jednostka może mieć maksymalnie 200 znaków.")]
        public string OrganizationalUnit { get; set; } = string.Empty;

        [Required(ErrorMessage = "Podaj język prowadzenia zajęć.")]
        [MaxLength(100, ErrorMessage = "Język może mieć maksymalnie 100 znaków.")]
        public string TeachingLanguage { get; set; } = string.Empty;

        public DegreeLevel DegreeLevel { get; set; }

        public StudyProfile StudyProfile { get; set; }

        [Required(ErrorMessage = "Podaj rok akademicki.")]
        [MaxLength(9, ErrorMessage = "Rok akademicki ma format RRRR/RRRR.")]
        public string AcademicYear { get; set; } = string.Empty;

        [Range(1, int.MaxValue, ErrorMessage = "Semestr musi być większy od 0.")]
        public int Semester { get; set; }

        [Range(0, 999.9, ErrorMessage = "Punkty ECTS muszą mieścić się w zakresie 0–999,9.")]
        public decimal EctsCredits { get; set; }

        public bool IsElective { get; set; }

        public string? InstructorsDescription { get; set; }

        public string? Objectives { get; set; }

        public string? Prerequisites { get; set; }

        public string? TeachingMethods { get; set; }

        public string? AssessmentRules { get; set; }

        public string? BasicLiterature { get; set; }

        public string? AdditionalLiterature { get; set; }

        public string? Remarks { get; set; }
    }
}
