using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.IO;
using Microsoft.OpenApi.Models;
using System.Reflection;

namespace Template.Infrastructure.OpenApi;

public static class Startup
{
    /// <summary>
    /// Adds Swagger documentation generation services.
    /// </summary>
    /// <param name="services">The IServiceCollection to add services to.</param>
    /// <returns>The IServiceCollection for chaining.</returns>
    public static IServiceCollection AddSwaggerDocs(this IServiceCollection services, IConfiguration config)
    {
        var swaggerSettings = new SwaggerSettings
        {
            Title = "API",
            Version = "v1",
            Description = "",
            ContactName = "",
            ContactEmail = "",
            License = false,
            LicenseName = ""
        };
        config.GetSection("SwaggerSettings").Bind(swaggerSettings);

        if (swaggerSettings.Enable)
        {
            services.AddSwaggerGen(cfg =>
            {
                cfg.SwaggerDoc(swaggerSettings.Version,
                    new OpenApiInfo
                    {
                        Title = swaggerSettings.Title,
                        Version = swaggerSettings.Version,
                        Description = swaggerSettings.Description,
                        Contact = new OpenApiContact
                        {
                            Name = swaggerSettings.ContactName,
                            Email = swaggerSettings.ContactEmail,
                            Url = !string.IsNullOrWhiteSpace(swaggerSettings.ContactUrl)
                                ? new Uri(swaggerSettings.ContactUrl)
                                : null
                        },
                        License = swaggerSettings.License
                            ? new OpenApiLicense
                            {
                                Name = swaggerSettings.LicenseName,
                                Url = !string.IsNullOrWhiteSpace(swaggerSettings.LicenseUrl)
                                    ? new Uri(swaggerSettings.LicenseUrl)
                                    : null
                            }
                            : null
                    });

                var xmlFiles = Directory.GetFiles(AppContext.BaseDirectory, "*.xml", SearchOption.TopDirectoryOnly);
                foreach (var xmlFile in xmlFiles)
                {
                    cfg.IncludeXmlComments(xmlFile);
                }
                
                cfg.CustomSchemaIds(type => type.ToString());
                cfg.UseInlineDefinitionsForEnums();
            });
        }

        return services;
    }

    public static IApplicationBuilder UseSwaggerDocs(this IApplicationBuilder app, IConfiguration config)
    {
        var swaggerSettings = new SwaggerSettings
        {
            Title = "API",
            Version = "v1",
            Description = "",
            ContactName = "",
            ContactEmail = "",
            License = false,
            LicenseName = ""
        };
        config.GetSection("SwaggerSettings").Bind(swaggerSettings);

        if (swaggerSettings.Enable)
        {
            app.UseSwagger().UseSwaggerUI(c =>
            {
                c.SwaggerEndpoint($"/swagger/{swaggerSettings.Version}/swagger.json",
                    $"{swaggerSettings.Title} {swaggerSettings.Version}");
            });
        }
        return app;
    }
}
