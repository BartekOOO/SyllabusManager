using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace Syllabus.Api.Models
{
    /// <summary>Reprezentuje przedmiot akademicki.</summary>
    [Index(nameof(Code), IsUnique = true)]
    public class Subject
    {
        /// <summary>Unikalny identyfikator przedmiotu.</summary>
        public int Id { get; set; }

        /// <summary>Unikalny kod przedmiotu.</summary>
        [MaxLength(30)]
        public string Code { get; set; } = null!;

        /// <summary>Nazwa przedmiotu w języku polskim.</summary>
        [MaxLength(200)]
        public string NamePl { get; set; } = null!;

        /// <summary>Nazwa przedmiotu w języku angielskim.</summary>
        [MaxLength(200)]
        public string NameEn { get; set; } = null!;

        /// <summary>Sylabusy przygotowane dla przedmiotu.</summary>
        public ICollection<Syllabus> Syllabuses { get; set; } = new List<Syllabus>();
    }
}
