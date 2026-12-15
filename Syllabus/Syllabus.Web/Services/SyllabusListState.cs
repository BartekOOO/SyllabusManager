using Syllabus.Web.Enums;

namespace Syllabus.Web.Services
{
    // trzyma kryteria listy, żeby po wejściu w szczegóły i powrocie nie trzeba było ich ustawiać od nowa
    public sealed class SyllabusListState
    {
        public SyllabusStatus Status { get; set; } = SyllabusStatus.Published;

        public string Sort { get; set; } = "name";

        // w filtrach pusty tekst albo 0 oznacza "bez filtra"
        public string Search { get; set; } = string.Empty;

        public int FieldOfStudyId { get; set; }

        public string DegreeLevel { get; set; } = string.Empty;

        public string StudyProfile { get; set; } = string.Empty;

        public string StudyMode { get; set; } = string.Empty;

        public int Semester { get; set; }

        public string AcademicYear { get; set; } = string.Empty;

        public void ClearFilters()
        {
            Search = string.Empty;
            FieldOfStudyId = 0;
            DegreeLevel = string.Empty;
            StudyProfile = string.Empty;
            StudyMode = string.Empty;
            Semester = 0;
            AcademicYear = string.Empty;
        }
    }
}
