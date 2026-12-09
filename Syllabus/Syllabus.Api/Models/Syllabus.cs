using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using Syllabus.Api.Enums;

namespace Syllabus.Api.Models
{
    /// <summary>Reprezentuje sylabus przedmiotu w określonym kontekście studiów.</summary>
    [Index(
        nameof(SubjectId),
        nameof(FieldOfStudyId),
        nameof(DegreeLevel),
        nameof(StudyProfile),
        nameof(AcademicYear),
        nameof(Semester),
        IsUnique = true)]
    public class Syllabus
    {
        /// <summary>Unikalny identyfikator sylabusa.</summary>
        public int Id { get; set; }

        /// <summary>Identyfikator przedmiotu opisanego przez sylabus.</summary>
        public int SubjectId { get; set; }

        /// <summary>Przedmiot opisany przez sylabus.</summary>
        public Subject Subject { get; set; } = null!;

        /// <summary>Identyfikator kierunku studiów.</summary>
        public int FieldOfStudyId { get; set; }

        /// <summary>Kierunek studiów, którego dotyczy sylabus.</summary>
        public FieldOfStudy FieldOfStudy { get; set; } = null!;

        /// <summary>Nazwa jednostki odpowiedzialnej za przedmiot.</summary>
        [MaxLength(200)]
        public string OrganizationalUnit { get; set; } = null!;

        /// <summary>Język prowadzenia zajęć.</summary>
        [MaxLength(100)]
        public string TeachingLanguage { get; set; } = null!;

        /// <summary>Poziom studiów, którego dotyczy sylabus.</summary>
        public DegreeLevel DegreeLevel { get; set; }

        /// <summary>Profil studiów, którego dotyczy sylabus.</summary>
        public StudyProfile StudyProfile { get; set; }

        /// <summary>Rok akademicki w formacie RRRR/RRRR.</summary>
        [MaxLength(9)]
        public string AcademicYear { get; set; } = null!;

        /// <summary>Numer semestru realizacji przedmiotu.</summary>
        public int Semester { get; set; }

        /// <summary>Liczba punktów ECTS przypisana do przedmiotu.</summary>
        [Precision(4, 1)]
        public decimal EctsCredits { get; set; }

        /// <summary>Informuje, czy przedmiot jest fakultatywny.</summary>
        public bool IsElective { get; set; }

        /// <summary>Opis osób prowadzących zajęcia.</summary>
        public string? InstructorsDescription { get; set; }

        /// <summary>Założenia i cele przedmiotu.</summary>
        public string? Objectives { get; set; }

        /// <summary>Wymagania wstępne dla uczestników przedmiotu.</summary>
        public string? Prerequisites { get; set; }

        /// <summary>Metody dydaktyczne używane podczas zajęć.</summary>
        public string? TeachingMethods { get; set; }

        /// <summary>Warunki zaliczenia i kryteria oceniania.</summary>
        public string? AssessmentRules { get; set; }

        /// <summary>Wykaz literatury podstawowej.</summary>
        public string? BasicLiterature { get; set; }

        /// <summary>Wykaz literatury uzupełniającej.</summary>
        public string? AdditionalLiterature { get; set; }

        /// <summary>Dodatkowe uwagi dotyczące przedmiotu.</summary>
        public string? Remarks { get; set; }

        /// <summary>Aktualny status sylabusa.</summary>
        public SyllabusStatus Status { get; set; } = SyllabusStatus.Draft;

        /// <summary>Identyfikator autora i koordynatora sylabusa.</summary>
        public int CreatedByUserId { get; set; }

        /// <summary>Autor i koordynator sylabusa.</summary>
        public User CreatedByUser { get; set; } = null!;

        /// <summary>Identyfikator użytkownika, który ostatnio zmienił sylabus.</summary>
        public int? UpdatedByUserId { get; set; }

        /// <summary>Użytkownik, który ostatnio zmienił sylabus.</summary>
        public User? UpdatedByUser { get; set; }

        /// <summary>Data i czas utworzenia sylabusa.</summary>
        public DateTime CreatedAt { get; set; }

        /// <summary>Data i czas ostatniej zmiany sylabusa.</summary>
        public DateTime? UpdatedAt { get; set; }

        /// <summary>Efekty uczenia się zdefiniowane w sylabusie.</summary>
        public ICollection<LearningOutcome> LearningOutcomes { get; set; } = new List<LearningOutcome>();

        /// <summary>Rodzaje zajęć zdefiniowane w sylabusie.</summary>
        public ICollection<SyllabusClass> Classes { get; set; } = new List<SyllabusClass>();

        /// <summary>Pozycje bilansu pracy studenta.</summary>
        public ICollection<SyllabusWorkload> Workloads { get; set; } = new List<SyllabusWorkload>();
    }
}
