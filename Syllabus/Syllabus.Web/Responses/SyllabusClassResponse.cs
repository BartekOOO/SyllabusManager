using Syllabus.Web.Enums;

namespace Syllabus.Web.Responses
{
    /// <summary>Rodzaj zajęć przypisany do sylabusa.</summary>
    public class SyllabusClassResponse
    {
        /// <summary>Identyfikator pozycji.</summary>
        public int Id { get; set; }
        /// <summary>Identyfikator sylabusa.</summary>
        public int SyllabusId { get; set; }
        /// <summary>Rodzaj zajęć.</summary>
        public ClassType ClassType { get; set; }
        /// <summary>Forma studiów.</summary>
        public StudyMode StudyMode { get; set; }
        /// <summary>Liczba godzin.</summary>
        public int Hours { get; set; }
        /// <summary>Treści programowe.</summary>
        public string? Topics { get; set; }
    }
}
