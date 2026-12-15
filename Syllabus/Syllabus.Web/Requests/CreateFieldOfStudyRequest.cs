using System.ComponentModel.DataAnnotations;

namespace Syllabus.Web.Requests
{
    /// <summary>Dane potrzebne do dodania kierunku studiów.</summary>
    public class CreateFieldOfStudyRequest
    {
        /// <summary>Nazwa kierunku studiów.</summary>
        [Required(ErrorMessage = "Podaj nazwę kierunku.")]
        [MaxLength(150, ErrorMessage = "Nazwa może mieć maksymalnie 150 znaków.")]
        public string Name { get; set; } = string.Empty;
    }
}
