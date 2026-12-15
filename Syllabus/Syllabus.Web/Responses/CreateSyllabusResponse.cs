namespace Syllabus.Web.Responses
{
    /// <summary>Sylabus zwracany przez API (poziom, profil i status jako tekst, tak jak w backendzie).</summary>
    public class CreateSyllabusResponse
    {
        /// <summary>Identyfikator sylabusa.</summary>
        public int Id { get; set; }
        /// <summary>Identyfikator przedmiotu.</summary>
        public int SubjectId { get; set; }
        /// <summary>Identyfikator kierunku.</summary>
        public int FieldOfStudyId { get; set; }
        /// <summary>Jednostka organizacyjna.</summary>
        public string OrganizationalUnit { get; set; } = string.Empty;
        /// <summary>Język zajęć.</summary>
        public string TeachingLanguage { get; set; } = string.Empty;
        /// <summary>Poziom studiów, nazwa wartości z enuma DegreeLevel.</summary>
        public string DegreeLevel { get; set; } = string.Empty;
        /// <summary>Profil studiów, nazwa wartości z enuma StudyProfile.</summary>
        public string StudyProfile { get; set; } = string.Empty;
        /// <summary>Rok akademicki.</summary>
        public string AcademicYear { get; set; } = string.Empty;
        /// <summary>Numer semestru.</summary>
        public int Semester { get; set; }
        /// <summary>Punkty ECTS.</summary>
        public decimal EctsCredits { get; set; }
        /// <summary>Czy przedmiot jest fakultatywny.</summary>
        public bool IsElective { get; set; }
        /// <summary>Status sylabusa, nazwa wartości z enuma SyllabusStatus.</summary>
        public string Status { get; set; } = string.Empty;
    }
}
