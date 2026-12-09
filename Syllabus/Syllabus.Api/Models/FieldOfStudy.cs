using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace Syllabus.Api.Models
{
    /// <summary>Reprezentuje kierunek studiów dostępny w systemie.</summary>
    [Index(nameof(Name), IsUnique = true)]
    public class FieldOfStudy
    {
        /// <summary>Unikalny identyfikator kierunku studiów.</summary>
        public int Id { get; set; }

        /// <summary>Unikalna nazwa kierunku studiów.</summary>
        [MaxLength(150)]
        public string Name { get; set; } = null!;

        /// <summary>Sylabusy przypisane do kierunku studiów.</summary>
        public ICollection<Syllabus> Syllabuses { get; set; } = new List<Syllabus>();
    }
}
