using System.Collections.Concurrent;

namespace Syllabus.Api
{
    /// <summary>Przechowuje aktywne sesje użytkowników w pamięci aplikacji.</summary>
    public static class SessionStore
    {
        /// <summary>Mapuje identyfikator sesji na identyfikator użytkownika.</summary>
        public static ConcurrentDictionary<string, int> Sessions { get; } = new();
    }
}
