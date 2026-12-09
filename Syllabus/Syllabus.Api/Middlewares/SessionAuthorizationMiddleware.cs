namespace Syllabus.Api.Middlewares
{
    /// <summary>Autoryzuje użytkownika na podstawie identyfikatora sesji z nagłówka.</summary>
    public class SessionAuthorizationMiddleware
    {
        /// <summary>Klucz, pod którym identyfikator użytkownika trafia do HttpContext.Items.</summary>
        public const string UserIdKey = "UserId";

        private const string AuthorizationScheme = "Session";
        private readonly RequestDelegate _next;

        /// <summary>Tworzy middleware autoryzacji sesji.</summary>
        /// <param name="next">Następny element potoku HTTP.</param>
        public SessionAuthorizationMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        /// <summary>Sprawdza sesję i przekazuje request do kolejnego elementu potoku.</summary>
        /// <param name="context">Kontekst aktualnego żądania HTTP.</param>
        public async Task InvokeAsync(HttpContext context)
        {
            if (!RequiresAuthorization(context))
            {
                await _next(context);
                return;
            }

            string? sessionId = ReadSessionId(context.Request);

            if (string.IsNullOrWhiteSpace(sessionId) ||
                !SessionStore.Sessions.TryGetValue(sessionId, out int userId))
            {
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                await context.Response.WriteAsJsonAsync(new DefaultException
                {
                    Message = "Brak aktywnej sesji użytkownika."
                });
                return;
            }

            context.Items[UserIdKey] = userId;
            await _next(context);
        }

        private static bool RequiresAuthorization(HttpContext context)
        {
            return context
                .GetEndpoint()?
                .Metadata
                .GetMetadata<SessionAuthorizeAttribute>() is not null;
        }

        private static string? ReadSessionId(HttpRequest request)
        {
            string header = request.Headers.Authorization.ToString();
            string prefix = $"{AuthorizationScheme} ";

            if (!header.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
                return null;

            return header[prefix.Length..].Trim();
        }
    }
}
