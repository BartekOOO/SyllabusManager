using System.ComponentModel.DataAnnotations;
using Syllabus.Web.Enums;

namespace Syllabus.Web.Requests
{
    public class CreateSyllabusWorkloadRequest
    {
        [Range(1, int.MaxValue, ErrorMessage = "Identyfikator sylabusa musi być większy od 0.")]
        public int SyllabusId { get; set; }

        public StudyMode StudyMode { get; set; }

        [Required(ErrorMessage = "Podaj nazwę aktywności.")]
        [MaxLength(300, ErrorMessage = "Nazwa może mieć maksymalnie 300 znaków.")]
        public string Activity { get; set; } = string.Empty;

        [Range(1, int.MaxValue, ErrorMessage = "Liczba godzin musi być większa od 0.")]
        public int Hours { get; set; }
    }
}
