namespace Syllabus.Api.Responses
{
    public class CreateSyllabusResponse
    {
        public int Id { get; set; }

        public int SubjectId { get; set; }

        public int FieldOfStudyId { get; set; }

        public string OrganizationalUnit { get; set; } = null!;

        public string TeachingLanguage { get; set; } = null!;

        public string DegreeLevel { get; set; } = null!;

        public string StudyProfile { get; set; } = null!;

        public string AcademicYear { get; set; } = null!;

        public int Semester { get; set; }

        public decimal EctsCredits { get; set; }

        public bool IsElective { get; set; }

        public string Status { get; set; } = null!;
    }
}