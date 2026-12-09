using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace Syllabus.Api.Swagger
{
    /// <summary>Oznacza w Swaggerze endpointy wymagające aktywnej sesji.</summary>
    public class SessionAuthorizeOperationFilter : IOperationFilter
    {
        /// <summary>Dodaje wymaganie nagłówka autoryzacji do zabezpieczonego endpointu.</summary>
        /// <param name="operation">Opis operacji OpenAPI.</param>
        /// <param name="context">Kontekst generowania dokumentacji.</param>
        public void Apply(OpenApiOperation operation, OperationFilterContext context)
        {
            bool requiresSession = context.MethodInfo
                    .GetCustomAttributes(true)
                    .OfType<SessionAuthorizeAttribute>()
                    .Any()
                || context.MethodInfo.DeclaringType?
                    .GetCustomAttributes(true)
                    .OfType<SessionAuthorizeAttribute>()
                    .Any() == true;

            if (!requiresSession)
                return;

            operation.Security.Add(new OpenApiSecurityRequirement
            {
                [new OpenApiSecurityScheme
                {
                    Reference = new OpenApiReference
                    {
                        Type = ReferenceType.SecurityScheme,
                        Id = "Session"
                    }
                }] = Array.Empty<string>()
            });
        }
    }
}
