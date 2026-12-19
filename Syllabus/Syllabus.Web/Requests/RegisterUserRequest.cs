using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Syllabus.Web.Requests
{
    public class RegisterUserRequest
    {
        [Required(ErrorMessage = "Podaj imię.")]
        [MaxLength(100, ErrorMessage = "Imię może mieć maksymalnie 100 znaków.")]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Podaj nazwisko.")]
        [MaxLength(100, ErrorMessage = "Nazwisko może mieć maksymalnie 100 znaków.")]
        public string LastName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Podaj adres e-mail.")]
        [EmailAddress(ErrorMessage = "Podaj poprawny adres e-mail.")]
        [MaxLength(255, ErrorMessage = "Adres e-mail może mieć maksymalnie 255 znaków.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Podaj hasło.")]
        public string Password { get; set; } = string.Empty;

        [JsonIgnore]
        [Required(ErrorMessage = "Powtórz hasło.")]
        [Compare(nameof(Password), ErrorMessage = "Hasła muszą być takie same.")]
        public string ConfirmPassword { get; set; } = string.Empty;
    }
}
