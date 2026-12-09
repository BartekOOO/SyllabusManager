using System.ComponentModel.DataAnnotations;

namespace Syllabus.Api.Requests
{
    /// <summary>Zawiera dane potrzebne do utworzenia przedmiotu.</summary>
    public class CreateSubjectRequest
    {
        /// <summary>Unikalny kod przedmiotu.</summary>
        [Required]
        [MaxLength(30)]
        public string Code { get; set; } = null!;

        /// <summary>Nazwa przedmiotu w języku polskim.</summary>
        [Required]
        [MaxLength(200)]
        public string NamePl { get; set; } = null!;

        /// <summary>Nazwa przedmiotu w języku angielskim.</summary>
        [Required]
        [MaxLength(200)]
        public string NameEn { get; set; } = null!;
    }
}
