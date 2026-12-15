using System.ComponentModel.DataAnnotations;

namespace Syllabus.Web.Requests
{
    /// <summary>Dane potrzebne do dodania przedmiotu.</summary>
    public class CreateSubjectRequest
    {
        /// <summary>Unikalny kod przedmiotu.</summary>
        [Required(ErrorMessage = "Podaj kod przedmiotu.")]
        [MaxLength(30, ErrorMessage = "Kod może mieć maksymalnie 30 znaków.")]
        public string Code { get; set; } = string.Empty;
        /// <summary>Nazwa przedmiotu w języku polskim.</summary>
        [Required(ErrorMessage = "Podaj nazwę po polsku.")]
        [MaxLength(200, ErrorMessage = "Nazwa może mieć maksymalnie 200 znaków.")]
        public string NamePl { get; set; } = string.Empty;
        /// <summary>Nazwa przedmiotu w języku angielskim.</summary>
        [Required(ErrorMessage = "Podaj nazwę po angielsku.")]
        [MaxLength(200, ErrorMessage = "Nazwa może mieć maksymalnie 200 znaków.")]
        public string NameEn { get; set; } = string.Empty;
    }
}
