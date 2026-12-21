using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;

namespace Movies.API.OpenApi
{
    // Adds the Bearer scheme to the OpenAPI document so Scalar can send the JWT
    internal sealed class BearerSecuritySchemeTransformer : IOpenApiDocumentTransformer
    {
        private const string SchemeName = "Bearer";

        public Task TransformAsync(
            OpenApiDocument document,
            OpenApiDocumentTransformerContext context,
            CancellationToken cancellationToken)
        {
            document.Components ??= new OpenApiComponents();
            document.Components.SecuritySchemes ??= new Dictionary<string, IOpenApiSecurityScheme>();
            document.Components.SecuritySchemes[SchemeName] = new OpenApiSecurityScheme
            {
                Type = SecuritySchemeType.Http,
                Scheme = "bearer",
                BearerFormat = "JWT",
                Description = "Paste the token from POST /api/Auth/login (without \"Bearer\")."
            };

            // Send the token with every request; endpoints without [Authorize] simply ignore it
            document.Security ??= [];
            document.Security.Add(new OpenApiSecurityRequirement
            {
                [new OpenApiSecuritySchemeReference(SchemeName, document)] = []
            });

            return Task.CompletedTask;
        }
    }
}
