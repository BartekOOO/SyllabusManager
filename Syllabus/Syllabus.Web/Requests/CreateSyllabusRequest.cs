using System.ComponentModel.DataAnnotations;
using Syllabus.Web.Enums;

namespace Syllabus.Web.Requests
{
    /// <summary>Dane potrzebne do utworzenia sylabusa.</summary>
    public class CreateSyllabusRequest
    {
        /// <summary>Identyfikator przedmiotu.</summary>
        [Range(1, int.MaxValue, ErrorMessage = "Wybierz przedmiot.")]
        public int SubjectId { get; set; }
        /// <summary>Identyfikator kierunku studiów.</summary>
        [Range(1, int.MaxValue, ErrorMessage = "Wybierz kierunek studiów.")]
        public int FieldOfStudyId { get; set; }
        /// <summary>Jednostka odpowiedzialna za przedmiot.</summary>
        [Required(ErrorMessage = "Podaj jednostkę organizacyjną.")]
        [MaxLength(200, ErrorMessage = "Jednostka może mieć maksymalnie 200 znaków.")]
        public string OrganizationalUnit { get; set; } = string.Empty;
        /// <summary>Język prowadzenia zajęć.</summary>
        [Required(ErrorMessage = "Podaj język prowadzenia zajęć.")]
        [MaxLength(100, ErrorMessage = "Język może mieć maksymalnie 100 znaków.")]
        public string TeachingLanguage { get; set; } = string.Empty;
        /// <summary>Poziom studiów.</summary>
        public DegreeLevel DegreeLevel { get; set; }
        /// <summary>Profil studiów.</summary>
        public StudyProfile StudyProfile { get; set; }
        /// <summary>Rok akademicki w formacie RRRR/RRRR.</summary>
        [Required(ErrorMessage = "Podaj rok akademicki.")]
        [MaxLength(9, ErrorMessage = "Rok akademicki ma format RRRR/RRRR.")]
        public string AcademicYear { get; set; } = string.Empty;
        /// <summary>Numer semestru.</summary>
        [Range(1, int.MaxValue, ErrorMessage = "Semestr musi być większy od 0.")]
        public int Semester { get; set; }
        /// <summary>Liczba punktów ECTS.</summary>
        [Range(0, 999.9, ErrorMessage = "Punkty ECTS muszą mieścić się w zakresie 0–999,9.")]
        public decimal EctsCredits { get; set; }
        /// <summary>Czy przedmiot jest fakultatywny.</summary>
        public bool IsElective { get; set; }
        /// <summary>Opis osób prowadzących zajęcia.</summary>
        public string? InstructorsDescription { get; set; }
        /// <summary>Założenia i cele przedmiotu.</summary>
        public string? Objectives { get; set; }
        /// <summary>Wymagania wstępne.</summary>
        public string? Prerequisites { get; set; }
        /// <summary>Metody dydaktyczne.</summary>
        public string? TeachingMethods { get; set; }
        /// <summary>Warunki zaliczenia i kryteria oceniania.</summary>
        public string? AssessmentRules { get; set; }
        /// <summary>Literatura podstawowa.</summary>
        public string? BasicLiterature { get; set; }
        /// <summary>Literatura uzupełniająca.</summary>
        public string? AdditionalLiterature { get; set; }
        /// <summary>Dodatkowe uwagi.</summary>
        public string? Remarks { get; set; }
    }
}
