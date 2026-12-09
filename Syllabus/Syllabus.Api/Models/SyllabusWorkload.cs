using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using Syllabus.Api.Enums;

namespace Syllabus.Api.Models
{
    /// <summary>Reprezentuje pozycję bilansu pracy własnej studenta.</summary>
    [Index(nameof(SyllabusId), nameof(StudyMode), nameof(Activity), IsUnique = true)]
    public class SyllabusWorkload
    {
        /// <summary>Unikalny identyfikator pozycji bilansu.</summary>
        public int Id { get; set; }

        /// <summary>Identyfikator sylabusa zawierającego pozycję.</summary>
        public int SyllabusId { get; set; }

        /// <summary>Sylabus zawierający pozycję bilansu.</summary>
        public Syllabus Syllabus { get; set; } = null!;

        /// <summary>Forma studiów, dla której podano nakład pracy.</summary>
        public StudyMode StudyMode { get; set; }

        /// <summary>Nazwa aktywności wykonywanej przez studenta.</summary>
        [MaxLength(300)]
        public string Activity { get; set; } = null!;

        /// <summary>Liczba godzin przeznaczona na aktywność.</summary>
        public int Hours { get; set; }
    }
}
