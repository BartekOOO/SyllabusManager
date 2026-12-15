using System.Net;

namespace Syllabus.Web.Services
{
    /// <summary>Błąd zwrócony przez API lub brak połączenia z serwerem.</summary>
    public sealed class ApiException : Exception
    {
        /// <summary>Kod odpowiedzi HTTP. Null oznacza, że API w ogóle nie odpowiedziało.</summary>
        public HttpStatusCode? StatusCode { get; }

        /// <summary>Tworzy wyjątek z gotowym komunikatem dla użytkownika.</summary>
        /// <param name="statusCode">Kod odpowiedzi HTTP albo null, gdy nie było odpowiedzi.</param>
        /// <param name="message">Komunikat, który można pokazać na stronie.</param>
        public ApiException(HttpStatusCode? statusCode, string message) : base(message)
        {
            StatusCode = statusCode;
        }
    }
}
