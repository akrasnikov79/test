using Figgle.Fonts;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Serilog;
using Serilog.Enrichers.WithCaller;
using Serilog.Events;
using Serilog.Exceptions;
using Serilog.Formatting.Compact;
using Serilog.Sinks.Elasticsearch;
using Template.Infrastructure.Options;

namespace Template.Infrastructure.Logging;

public static class Startup
{
    public static WebApplicationBuilder AddLogger(this WebApplicationBuilder builder, IConfiguration configuration)
    {
        builder.Services.AddOptionsFactory<LoggerSettings>(OptionsLifetime.Singleton);
        //builder.Services.AddOptions<LoggerSettings>().BindConfiguration(nameof(LoggerSettings));

        _ = builder.Host.UseSerilog((_, sp, serilogConfig) =>
        {
            var loggerSettings = sp.GetRequiredService<IOptions<LoggerSettings>>().Value;

            string appName = loggerSettings.AppName;
            //string elasticSearchUrl = loggerSettings.ElasticSearchUrl;
            //string elasticUsername = loggerSettings.ElasticUsername;
            //string elasticPassword = loggerSettings.ElasticPassword;
            bool writeToFile = loggerSettings.WriteToFile;
            bool structuredConsoleLogging = loggerSettings.StructuredConsoleLogging;
            string minLogLevel = loggerSettings.MinimumLogLevel;

            ConfigureEnriches(serilogConfig, appName);
            ConfigureConsoleLogging(serilogConfig, structuredConsoleLogging);
            ConfigureWriteToFile(serilogConfig, writeToFile);

            //ConfigureElasticSearch(builder, serilogConfig, appName, elasticSearchUrl, elasticUsername, elasticPassword);

            SetMinimumLogLevel(serilogConfig, minLogLevel);
            OverideMinimumLogLevel(serilogConfig);
            Console.WriteLine(FiggleFonts.Standard.Render(loggerSettings.AppName));
        });

        return builder;
    }

    private static void ConfigureEnriches(LoggerConfiguration serilogConfig, string appName)
    {
        serilogConfig
                        .Enrich.FromLogContext()
                        .Enrich.WithProperty("Application", appName)
                        .Enrich.WithExceptionDetails()
                        .Enrich.WithMachineName()
                        .Enrich.WithProcessId()
                        .Enrich.WithThreadId()
                        .Enrich.WithCaller(); // Автоматически добавит ClassName, MethodName, FilePath;
    }

    private static void ConfigureConsoleLogging(LoggerConfiguration serilogConfig, bool structuredConsoleLogging)
    {
        if (structuredConsoleLogging)
        {
            serilogConfig.WriteTo.Async(wt => wt.Console(new CompactJsonFormatter()));
            return;
        }

        serilogConfig
            .WriteTo
            .Async(wt => wt.Console(outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} [{Level:u3}] {SourceContext} {Message}  (at {ClassName} class in {MethodName} method){NewLine}{Exception}"));

    }

    private static void ConfigureWriteToFile(LoggerConfiguration serilogConfig, bool writeToFile)
    {
        if (writeToFile)
        {
            serilogConfig.WriteTo.File(
             new CompactJsonFormatter(),
             "Logs/logs.json",
             restrictedToMinimumLevel: LogEventLevel.Information,
             rollingInterval: RollingInterval.Day,
             retainedFileCountLimit: 5);
        }
    }

    private static void ConfigureElasticSearch(WebApplicationBuilder builder, LoggerConfiguration serilogConfig, string appName, string elasticSearchUrl, string elasticUsername, string elasticPassword)
    {
        if (!string.IsNullOrEmpty(elasticSearchUrl))
        {
            string? formattedAppName = appName?.ToLower().Replace(".", "-").Replace(" ", "-");
            string indexFormat = $"{formattedAppName}-logs-{builder.Environment.EnvironmentName?.ToLower().Replace(".", "-")}-{DateTime.UtcNow:yyyy-MM}";

            string normalizedUrl = NormalizeElasticsearchUrl(elasticSearchUrl);

            var elasticSinkOptions = new ElasticsearchSinkOptions(new Uri(normalizedUrl))
            {
                AutoRegisterTemplate = true,
                IndexFormat = indexFormat,
                MinimumLogEventLevel = LogEventLevel.Information,
                // Дополнительные настройки для Docker
                EmitEventFailure = EmitEventFailureHandling.WriteToSelfLog |
                                 EmitEventFailureHandling.WriteToFailureSink,

                // Увеличиваем таймауты для контейнеров
                Period = TimeSpan.FromSeconds(2),
                BatchPostingLimit = 50
            };

            if (!string.IsNullOrEmpty(elasticUsername) && !string.IsNullOrEmpty(elasticPassword))
            {
                elasticSinkOptions.ModifyConnectionSettings = connectionConfiguration =>
                    connectionConfiguration
                        .BasicAuthentication(elasticUsername, elasticPassword)
                        .RequestTimeout(TimeSpan.FromSeconds(60))
                        .PingTimeout(TimeSpan.FromSeconds(10));
            }
            else
            {
                elasticSinkOptions.ModifyConnectionSettings = connectionConfiguration =>
                    connectionConfiguration
                        .RequestTimeout(TimeSpan.FromSeconds(60))
                        .PingTimeout(TimeSpan.FromSeconds(10));
            }

            serilogConfig.WriteTo.Async(writeTo =>
                writeTo.Elasticsearch(elasticSinkOptions)).Enrich.WithProperty("Environment", builder.Environment.EnvironmentName!);

        }
        else
        {
            Console.WriteLine($"  ❌ Elasticsearch is not configured");
        }
    }

    /// <summary>
    /// Нормализует URL Elasticsearch для работы с Docker контейнерами
    /// </summary>
    private static string NormalizeElasticsearchUrl(string elasticSearchUrl)
    {
        if (string.IsNullOrWhiteSpace(elasticSearchUrl))
            throw new ArgumentException("Elasticsearch URL cannot be empty", nameof(elasticSearchUrl));

        string url = elasticSearchUrl.Trim();

        // Если URL уже содержит протокол, возвращаем как есть
        if (url.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
            url.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
        {
            return url;
        }

        // Если это алиас Docker контейнера без протокола и порта
        if (!url.Contains("://") && !url.Contains(":"))
        {
            // Добавляем протокол и стандартный порт Elasticsearch
            return $"http://{url}:9200";
        }

        // Если есть порт, но нет протокола
        if (!url.Contains("://"))
        {
            return $"http://{url}";
        }

        return url;
    }

    private static void OverideMinimumLogLevel(LoggerConfiguration serilogConfig)
    {
        serilogConfig
                     .MinimumLevel.Override("Microsoft", LogEventLevel.Error)
                     .MinimumLevel.Override("Hangfire", LogEventLevel.Warning)
                     .MinimumLevel.Override("Microsoft.Hosting.Lifetime", LogEventLevel.Information)
                     .MinimumLevel.Override("Microsoft.EntityFrameworkCore", LogEventLevel.Fatal)
                     .MinimumLevel.Override("Microsoft.EntityFrameworkCore.Update", LogEventLevel.Warning)
                     .MinimumLevel.Override("Microsoft.EntityFrameworkCore.Database.Command", LogEventLevel.Fatal); // видеть только важное;
    }

    private static void SetMinimumLogLevel(LoggerConfiguration serilogConfig, string minLogLevel)
    {
        switch (minLogLevel.ToLower())
        {
            case "debug":
                serilogConfig.MinimumLevel.Debug();
                break;
            case "information":
                serilogConfig.MinimumLevel.Information();
                break;
            case "warning":
                serilogConfig.MinimumLevel.Warning();
                break;
            default:
                serilogConfig.MinimumLevel.Information();
                break;
        }
    }
}
