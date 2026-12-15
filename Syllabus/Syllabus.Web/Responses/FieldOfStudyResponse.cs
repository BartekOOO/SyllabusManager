namespace Syllabus.Web.Responses
{
    /// <summary>Podstawowe dane kierunku studiów.</summary>
    public class FieldOfStudyResponse
    {
        /// <summary>Identyfikator kierunku.</summary>
        public int Id { get; set; }
        /// <summary>Nazwa kierunku.</summary>
        public string Name { get; set; } = string.Empty;
    }
}
