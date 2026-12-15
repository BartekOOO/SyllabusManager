using System.ComponentModel.DataAnnotations;
using Syllabus.Web.Enums;

namespace Syllabus.Web.Requests
{
    /// <summary>Dane potrzebne do dodania rodzaju zajęć.</summary>
    public class CreateSyllabusClassRequest
    {
        /// <summary>Identyfikator sylabusa.</summary>
        [Range(1, int.MaxValue, ErrorMessage = "Identyfikator sylabusa musi być większy od 0.")]
        public int SyllabusId { get; set; }
        /// <summary>Rodzaj zajęć.</summary>
        public ClassType ClassType { get; set; }
        /// <summary>Forma studiów.</summary>
        public StudyMode StudyMode { get; set; }
        /// <summary>Liczba godzin.</summary>
        [Range(1, int.MaxValue, ErrorMessage = "Liczba godzin musi być większa od 0.")]
        public int Hours { get; set; }
        /// <summary>Treści programowe.</summary>
        public string? Topics { get; set; }
    }
}
