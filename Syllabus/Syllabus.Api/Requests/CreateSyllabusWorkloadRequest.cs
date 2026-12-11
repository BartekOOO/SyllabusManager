using Syllabus.Api.Enums;
using System.ComponentModel.DataAnnotations;

namespace Syllabus.Api.Requests
{
    public class CreateSyllabusWorkloadRequest
    {
        public int SyllabusId { get; set; }
        public StudyMode StudyMode { get; set; }
        public string Activity { get; set; } = null!;
        [Range(1, int.MaxValue, ErrorMessage = "Liczba godzin musi byæ wiêksza od 0.")]
        public int Hours { get; set; }
    }
}