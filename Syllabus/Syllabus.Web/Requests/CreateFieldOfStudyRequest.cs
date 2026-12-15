using System.ComponentModel.DataAnnotations;

namespace Syllabus.Web.Requests
{
    public class CreateFieldOfStudyRequest
    {
        [Required(ErrorMessage = "Podaj nazwę kierunku.")]
        [MaxLength(150, ErrorMessage = "Nazwa może mieć maksymalnie 150 znaków.")]
        public string Name { get; set; } = string.Empty;
    }
}
