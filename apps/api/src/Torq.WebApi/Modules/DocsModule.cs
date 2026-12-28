using System.Reflection;
using Microsoft.OpenApi.Models;
using Scalar.AspNetCore;

namespace Torq.WebApi.Modules;

/// <summary>Configures OpenAPI generation, Swagger UI (<c>/swagger</c>), and Scalar UI (<c>/scalar/v1</c>) from XML docs.</summary>
public static class DocsModule
{
    public static IServiceCollection AddTorqDocs(this IServiceCollection services)
    {
        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc("v1", new()
            {
                Title = "TORQ Commerce API",
                Version = "v1",
                Description = "Precision Tools & Workshop Equipment Commerce Platform API"
            });

            var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
            var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
            if (File.Exists(xmlPath))
            {
                options.IncludeXmlComments(xmlPath, includeControllerXmlComments: true);
            }
            options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
            {
                Name = "Authorization",
                Type = SecuritySchemeType.Http,
                Scheme = "bearer",
                BearerFormat = "JWT",
                In = ParameterLocation.Header,
                Description = "Paste your JWT access token here."
            });
            options.AddSecurityRequirement(new OpenApiSecurityRequirement
            {
                {
                    new OpenApiSecurityScheme
                    {
                        Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
                    },
                    Array.Empty<string>()
                }
            });
        });

        return services;
    }

    public static WebApplication MapTorqDocs(this WebApplication app)
    {
        if (app.Environment.IsDevelopment() || app.Environment.IsEnvironment("Testing"))
        {
            app.UseSwagger();
            app.UseSwaggerUI();
            app.MapScalarApiReference("/scalar/v1", options =>
            {
                options.Title = "TORQ Commerce API";
                options.OpenApiRoutePattern = "/swagger/v1/swagger.json";
                options.Theme = ScalarTheme.DeepSpace;
            });
        }

        return app;
    }
}
