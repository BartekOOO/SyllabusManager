
using System.ComponentModel.DataAnnotations;
using Syllabus.Api.Enums;

namespace Syllabus.Api.Requests
{
    public class UpdateSyllabusClassRequest
    {
        [Range(1, int.MaxValue, ErrorMessage = "Identyfikator sylabusa musi byæ wiêkszy od 0.")]
        public int SyllabusId { get; set; }

        [Range(0, 6, ErrorMessage = "Nieprawid³owy rodzaj zajêæ.")]
        public ClassType ClassType { get; set; }

        [Range(0, 1, ErrorMessage = "Nieprawid³owa forma studiów.")]
        public StudyMode StudyMode { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Liczba godzin musi byæ wiêksza od 0.")]
        public int Hours { get; set; }

        public string? Topics { get; set; }
    }
}
