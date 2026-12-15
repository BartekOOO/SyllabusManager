using System.ComponentModel.DataAnnotations;

namespace Syllabus.Web.Requests
{
    public class LoginRequest
    {
        [Required(ErrorMessage = "Podaj adres e-mail.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Podaj hasło.")]
        public string Password { get; set; } = string.Empty;
    }
}
