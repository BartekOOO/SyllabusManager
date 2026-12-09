using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using Syllabus.Api.Enums;

namespace Syllabus.Api.Models
{
    /// <summary>Reprezentuje konto użytkownika systemu.</summary>
    [Index(nameof(Email), IsUnique = true)]
    public class User
    {
        /// <summary>Unikalny identyfikator użytkownika.</summary>
        public int Id { get; set; }

        /// <summary>Imię użytkownika.</summary>
        [MaxLength(100)]
        public string FirstName { get; set; } = null!;

        /// <summary>Nazwisko użytkownika.</summary>
        [MaxLength(100)]
        public string LastName { get; set; } = null!;

        /// <summary>Unikalny adres e-mail używany do logowania.</summary>
        [MaxLength(255)]
        public string Email { get; set; } = null!;

        /// <summary>Skrót kryptograficzny hasła użytkownika.</summary>
        [MaxLength(500)]
        public string PasswordHash { get; set; } = null!;

        /// <summary>Rola określająca uprawnienia użytkownika.</summary>
        public UserRole Role { get; set; }

        /// <summary>Sylabusy utworzone przez użytkownika.</summary>
        public ICollection<Syllabus> CreatedSyllabuses { get; set; } = new List<Syllabus>();

        /// <summary>Sylabusy ostatnio zmodyfikowane przez użytkownika.</summary>
        public ICollection<Syllabus> UpdatedSyllabuses { get; set; } = new List<Syllabus>();
    }
}
