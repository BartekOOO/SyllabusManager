namespace Syllabus.Api.Responses
{
    /// <summary>Przedstawia podstawowe dane przedmiotu.</summary>
    public class SubjectResponse
    {
        /// <summary>Unikalny identyfikator przedmiotu.</summary>
        public int Id { get; set; }

        /// <summary>Unikalny kod przedmiotu.</summary>
        public string Code { get; set; } = null!;

        /// <summary>Nazwa przedmiotu w języku polskim.</summary>
        public string NamePl { get; set; } = null!;

        /// <summary>Nazwa przedmiotu w języku angielskim.</summary>
        public string NameEn { get; set; } = null!;
    }
}
