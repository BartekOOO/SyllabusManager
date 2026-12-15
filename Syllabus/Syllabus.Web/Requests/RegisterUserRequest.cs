using System.ComponentModel.DataAnnotations;

namespace Syllabus.Web.Requests
{
    /// <summary>Dane potrzebne do utworzenia konta.</summary>
    public class RegisterUserRequest
    {
        /// <summary>Imię użytkownika.</summary>
        [Required(ErrorMessage = "Podaj imię.")]
        [MaxLength(100, ErrorMessage = "Imię może mieć maksymalnie 100 znaków.")]
        public string FirstName { get; set; } = string.Empty;
        /// <summary>Nazwisko użytkownika.</summary>
        [Required(ErrorMessage = "Podaj nazwisko.")]
        [MaxLength(100, ErrorMessage = "Nazwisko może mieć maksymalnie 100 znaków.")]
        public string LastName { get; set; } = string.Empty;
        /// <summary>Adres e-mail używany do logowania.</summary>
        [Required(ErrorMessage = "Podaj adres e-mail.")]
        [EmailAddress(ErrorMessage = "Podaj poprawny adres e-mail.")]
        [MaxLength(255, ErrorMessage = "Adres e-mail może mieć maksymalnie 255 znaków.")]
        public string Email { get; set; } = string.Empty;
        /// <summary>Hasło użytkownika.</summary>
        [Required(ErrorMessage = "Podaj hasło.")]
        public string Password { get; set; } = string.Empty;
    }
}
