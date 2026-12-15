using System.Net;

namespace Syllabus.Web.Services
{
    public sealed class ApiException : Exception
    {
        // null, gdy API w ogóle nie odpowiedziało
        public HttpStatusCode? StatusCode { get; }

        public ApiException(HttpStatusCode? statusCode, string message) : base(message)
        {
            StatusCode = statusCode;
        }
    }
}
