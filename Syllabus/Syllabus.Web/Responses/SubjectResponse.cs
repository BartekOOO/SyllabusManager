namespace Syllabus.Web.Responses
{
    /// <summary>Podstawowe dane przedmiotu.</summary>
    public class SubjectResponse
    {
        /// <summary>Identyfikator przedmiotu.</summary>
        public int Id { get; set; }
        /// <summary>Kod przedmiotu.</summary>
        public string Code { get; set; } = string.Empty;
        /// <summary>Nazwa po polsku.</summary>
        public string NamePl { get; set; } = string.Empty;
        /// <summary>Nazwa po angielsku.</summary>
        public string NameEn { get; set; } = string.Empty;
    }
}
