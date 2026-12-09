using Microsoft.EntityFrameworkCore;
using Syllabus.Api.Enums;

namespace Syllabus.Api.Models
{
    /// <summary>Reprezentuje jeden rodzaj zajęć prowadzonych w ramach sylabusa.</summary>
    [Index(nameof(SyllabusId), nameof(ClassType), nameof(StudyMode), IsUnique = true)]
    public class SyllabusClass
    {
        /// <summary>Unikalny identyfikator pozycji zajęć.</summary>
        public int Id { get; set; }

        /// <summary>Identyfikator sylabusa zawierającego zajęcia.</summary>
        public int SyllabusId { get; set; }

        /// <summary>Sylabus zawierający zajęcia.</summary>
        public Syllabus Syllabus { get; set; } = null!;

        /// <summary>Rodzaj zajęć dydaktycznych.</summary>
        public ClassType ClassType { get; set; }

        /// <summary>Forma studiów, dla której określono zajęcia.</summary>
        public StudyMode StudyMode { get; set; }

        /// <summary>Liczba godzin zajęć.</summary>
        public int Hours { get; set; }

        /// <summary>Treści programowe realizowane podczas zajęć.</summary>
        public string? Topics { get; set; }
    }
}
