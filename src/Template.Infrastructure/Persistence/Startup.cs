using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Serilog;
using Template.Domain.Common.Interfaces;
using Template.Domain.Common.Persistence;
using Template.Domain.Interfaces.Persistence;
using Template.Infrastructure.Common;
using Template.Infrastructure.Options;
using Template.Infrastructure.Persistence.Configuration;
using Template.Infrastructure.Persistence.ConnectionString;
using Template.Infrastructure.Persistence.ConnectionString.Interfaces;
using Template.Infrastructure.Persistence.Context;
using Template.Infrastructure.Persistence.Interceptor;
using Template.Infrastructure.Persistence.Repositories;

namespace Template.Infrastructure.Persistence;

internal static class Startup
{
    private static readonly ILogger _logger = Log.ForContext(typeof(Startup));

    internal static IServiceCollection AddPersistence(this IServiceCollection services, IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);

        var settings =
           configuration.GetSection(nameof(PostgresDatabaseSettings))
                   .Get<PostgresDatabaseSettings>() ?? new PostgresDatabaseSettings();

        switch (settings.DbContextFactory)
        {
            case true:
                DatabaseContextFactory(services);
                break;
            case false:
                DatabaseContext(services);
                break;
        }
        ;

        services.AddOptionsFactory<PostgresDatabaseSettings>(OptionsLifetime.Singleton);

        services.AddTransient<IConnectionStringSecurer, ConnectionStringSecurer>();
        services.AddTransient<IConnectionStringValidator, ConnectionStringValidator>();

        services.AddRepositories();

        services.AddInterceptor(configuration);

        return services;
    }
    private static void DatabaseContextFactory(IServiceCollection services)
    {
        _logger.Information($"Using DatabaseContextFactory for {nameof(PostgresDbContext)}");

        services.AddScoped(typeof(IPostgresFactoryRepository<>), typeof(PostgresFactoryRepository<>));

        services.AddDbContextFactory<PostgresDbContext>((p, m) =>
        {
            var settings = p.GetRequiredService<IOptions<PostgresDatabaseSettings>>().Value;
            m.UseDatabase(settings.DBProvider, settings.ConnectionString);
            m.UseSnakeCaseNamingConvention();
        });
    }

    private static void DatabaseContext(IServiceCollection services)
    {
        _logger.Information($"Using DatabaseContext for {nameof(PostgresDbContext)}");

        services.AddScoped(typeof(IPostgresRepository<>), typeof(PostgresRepository<>));

        services.AddDbContext<PostgresDbContext>((p, m) =>
        {
            var settings = p.GetRequiredService<IOptions<PostgresDatabaseSettings>>().Value;
            m.UseDatabase(settings.DBProvider, settings.ConnectionString);
            m.UseSnakeCaseNamingConvention();
        });
    }

    private static DbContextOptionsBuilder UseDatabase(this DbContextOptionsBuilder builder, string dbProvider, string connectionString)
    {
        _logger.Information("DB Provider: {dbProvider}", dbProvider);
        _logger.Information("Connection String: {connectionString}", connectionString);

        return dbProvider.ToLowerInvariant() switch
        {
            DbProviderKeys.Npgsql => builder.UseNpgsql(connectionString, e =>
            {
                //e.MigrationsAssembly(typeof(PostgresDbContext).Assembly.FullName);
                e.MigrationsAssembly("Migrators.Postgres");
                e.CommandTimeout(60); // Увеличиваем таймаут для больших операций
            })
            .EnableServiceProviderCaching() // Кеширование провайдера сервисов
            .EnableSensitiveDataLogging(false) // Отключаем в продакшене
            .ConfigureWarnings(warnings =>
            {
                warnings.Ignore(Microsoft.EntityFrameworkCore.Diagnostics.CoreEventId.SensitiveDataLoggingEnabledWarning);
            }),

            _ => throw new InvalidOperationException($"DB Provider {dbProvider} is not supported."),
        };
    }

    private static IServiceCollection AddRepositories(this IServiceCollection services)
    { 

        var rootTypes = typeof(IAggregateRoot).Assembly.GetExportedTypes()
                        .Where(t => typeof(IAggregateRoot).IsAssignableFrom(t) && t.IsClass)
                        .ToList();

        foreach (var rootType in rootTypes)
        {
            // Add ReadRepositories.
            services
                .AddTransient(typeof(IReadRepository<>).MakeGenericType(rootType),
                sp => sp.GetRequiredService(typeof(IRepository<>).MakeGenericType(rootType)));
        }
        return services;
    }
}
