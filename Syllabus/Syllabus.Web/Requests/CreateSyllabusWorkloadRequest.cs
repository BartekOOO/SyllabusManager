using System.ComponentModel.DataAnnotations;
using Syllabus.Web.Enums;

namespace Syllabus.Web.Requests
{
    /// <summary>Dane potrzebne do dodania pozycji nakładu pracy.</summary>
    public class CreateSyllabusWorkloadRequest
    {
        /// <summary>Identyfikator sylabusa.</summary>
        [Range(1, int.MaxValue, ErrorMessage = "Identyfikator sylabusa musi być większy od 0.")]
        public int SyllabusId { get; set; }
        /// <summary>Forma studiów.</summary>
        public StudyMode StudyMode { get; set; }
        /// <summary>Nazwa aktywności studenta.</summary>
        [Required(ErrorMessage = "Podaj nazwę aktywności.")]
        [MaxLength(300, ErrorMessage = "Nazwa może mieć maksymalnie 300 znaków.")]
        public string Activity { get; set; } = string.Empty;
        /// <summary>Liczba godzin.</summary>
        [Range(1, int.MaxValue, ErrorMessage = "Liczba godzin musi być większa od 0.")]
        public int Hours { get; set; }
    }
}
