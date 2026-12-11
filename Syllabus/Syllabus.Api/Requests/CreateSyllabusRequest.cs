using System.ComponentModel.DataAnnotations;
using Syllabus.Api.Enums;

namespace Syllabus.Api.Requests
{
    public class CreateSyllabusRequest
    {
        [Required]
        public int SubjectId { get; set; }

        [Required]
        public int FieldOfStudyId { get; set; }

        [Required]
        [MaxLength(200)]
        public string OrganizationalUnit { get; set; } = null!;

        [Required]
        [MaxLength(100)]
        public string TeachingLanguage { get; set; } = null!;

        public DegreeLevel DegreeLevel { get; set; }

        public StudyProfile StudyProfile { get; set; }

        [Required]
        [MaxLength(9)]
        public string AcademicYear { get; set; } = null!;

        [Range(1, int.MaxValue)]
        public int Semester { get; set; }

        [Range(0, 999.9)]
        public decimal EctsCredits { get; set; }

        public bool IsElective { get; set; }

        public string? InstructorsDescription { get; set; }

        public string? Objectives { get; set; }

        public string? Prerequisites { get; set; }

        public string? TeachingMethods { get; set; }

        public string? AssessmentRules { get; set; }

        public string? BasicLiterature { get; set; }

        public string? AdditionalLiterature { get; set; }

        public string? Remarks { get; set; }
    }
}
