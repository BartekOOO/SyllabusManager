using System.ComponentModel.DataAnnotations;

namespace Syllabus.Web.Requests
{
    /// <summary>Dane potrzebne do zalogowania.</summary>
    public class LoginRequest
    {
        /// <summary>Adres e-mail użytkownika.</summary>
        [Required(ErrorMessage = "Podaj adres e-mail.")]
        public string Email { get; set; } = string.Empty;
        /// <summary>Hasło użytkownika.</summary>
        [Required(ErrorMessage = "Podaj hasło.")]
        public string Password { get; set; } = string.Empty;
    }
}
