using Syllabus.Web.Enums;

namespace Syllabus.Web.Responses
{
    /// <summary>Pozycja nakładu pracy studenta.</summary>
    public class SyllabusWorkloadResponse
    {
        /// <summary>Identyfikator pozycji.</summary>
        public int Id { get; set; }
        /// <summary>Identyfikator sylabusa.</summary>
        public int SyllabusId { get; set; }
        /// <summary>Forma studiów.</summary>
        public StudyMode StudyMode { get; set; }
        /// <summary>Nazwa aktywności.</summary>
        public string Activity { get; set; } = string.Empty;
        /// <summary>Liczba godzin.</summary>
        public int Hours { get; set; }
    }
}
