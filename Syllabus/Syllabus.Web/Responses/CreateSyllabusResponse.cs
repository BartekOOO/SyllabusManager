namespace Syllabus.Web.Responses
{
    public class CreateSyllabusResponse
    {
        public int Id { get; set; }

        public int SubjectId { get; set; }

        public int FieldOfStudyId { get; set; }

        public string OrganizationalUnit { get; set; } = string.Empty;

        public string TeachingLanguage { get; set; } = string.Empty;

        public string DegreeLevel { get; set; } = string.Empty;

        public string StudyProfile { get; set; } = string.Empty;

        public string AcademicYear { get; set; } = string.Empty;

        public int Semester { get; set; }

        public decimal EctsCredits { get; set; }

        public bool IsElective { get; set; }

        public string Status { get; set; } = string.Empty;
    }
}
