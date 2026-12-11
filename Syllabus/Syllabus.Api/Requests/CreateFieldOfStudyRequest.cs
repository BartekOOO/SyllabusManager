
using System.ComponentModel.DataAnnotations;

namespace Syllabus.Api.Requests
{
        public class CreateFieldOfStudyRequest
    {
        [Required]
        [MaxLength(150)]
        public string Name { get; set; } = null!;
    }
}
