
using System.ComponentModel.DataAnnotations;

namespace Syllabus.Api.Requests
{
    public class UpdateSubjectRequest
    {
        [Required]
        [MaxLength(30)]
        public string Code { get; set; } = null!;

        [Required]
        [MaxLength(200)]
        public string NamePl { get; set; } = null!;

        [Required]
        [MaxLength(200)]
        public string NameEn { get; set; } = null!;
    }
}
