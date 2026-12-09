using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using Syllabus.Api.Enums;

namespace Syllabus.Api.Models
{
    /// <summary>Reprezentuje efekt uczenia się przypisany do sylabusa.</summary>
    [Index(nameof(SyllabusId), nameof(Symbol), IsUnique = true)]
    public class LearningOutcome
    {
        /// <summary>Unikalny identyfikator efektu uczenia się.</summary>
        public int Id { get; set; }

        /// <summary>Identyfikator sylabusa zawierającego efekt.</summary>
        public int SyllabusId { get; set; }

        /// <summary>Sylabus zawierający efekt uczenia się.</summary>
        public Syllabus Syllabus { get; set; } = null!;

        /// <summary>Krótki symbol efektu, np. W_01.</summary>
        [MaxLength(20)]
        public string Symbol { get; set; } = null!;

        /// <summary>Kategoria efektu uczenia się.</summary>
        public LearningOutcomeCategory Category { get; set; }

        /// <summary>Treść efektu uczenia się.</summary>
        public string Description { get; set; } = null!;

        /// <summary>Kody powiązanych kierunkowych efektów uczenia się.</summary>
        [MaxLength(200)]
        public string ProgramOutcomeCodes { get; set; } = null!;

        /// <summary>Sposób sprawdzenia osiągnięcia efektu.</summary>
        public string? VerificationMethod { get; set; }
    }
}
