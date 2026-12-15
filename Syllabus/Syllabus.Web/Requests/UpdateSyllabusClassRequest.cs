using System.ComponentModel.DataAnnotations;
using Syllabus.Web.Enums;

namespace Syllabus.Web.Requests
{
    public class UpdateSyllabusClassRequest
    {
        [Range(1, int.MaxValue, ErrorMessage = "Identyfikator sylabusa musi być większy od 0.")]
        public int SyllabusId { get; set; }

        public ClassType ClassType { get; set; }

        public StudyMode StudyMode { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Liczba godzin musi być większa od 0.")]
        public int Hours { get; set; }

        public string? Topics { get; set; }
    }
}
