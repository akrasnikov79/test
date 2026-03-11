using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using OpenTelemetry.Exporter;
using OpenTelemetry.Logs;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using Serilog;
using Template.Infrastructure.Observability;

namespace Template.Infrastructure.Observability;

public static class Startup
{
    private static readonly ILogger _logger = Log.ForContext(typeof(Startup));

    public static IServiceCollection AddOpenTelemetry(this IServiceCollection services, IConfiguration configuration)
    {


        //var validator = new OpenTelemetrySettingsValidator();

        //var result = validator.Validate(telemetrySettings);

        //if (!result.IsValid)
        //{
        //    foreach (var error in result.Errors)
        //    {
        //        logger.LogError(error.ErrorMessage);
        //    }
        //    throw new InvalidOperationException("Configuration validation failed.");
        //}

        //services.Configure<OpenTelemetrySettings>(configuration.GetSection(nameof(OpenTelemetrySettings)));

        //if (!telemetrySettings.EnableTracing && !telemetrySettings.EnableMetrics)
        //{
        //    logger?.LogWarning("OpenTelemetry is disabled: both tracing and metrics are turned off");
        //    return services;
        //}

        var telemetrySettings = configuration.GetSection(nameof(OpenTelemetrySettings)).Get<OpenTelemetrySettings>();

        if (telemetrySettings == null)
        {
            _logger.Warning("OpenTelemetrySettings section is missing in configuration. Skipping OpenTelemetry setup.");
            return services;
        }

        services.AddOpenTelemetry()
            .ConfigureResource(resource => resource
                .AddService(
                    serviceName: telemetrySettings.ServiceName,
                    serviceVersion: telemetrySettings.ServiceVersion))
            .WithTracing(tracing =>
            {
                if (telemetrySettings.EnableTracing)
                {
                    _logger.Information("Configuring OpenTelemetry tracing with sampling ratio: {SamplingRatio}", telemetrySettings.SamplingRatio);

                    tracing
                        .AddAspNetCoreInstrumentation()
                        .AddHttpClientInstrumentation()
                        .AddEntityFrameworkCoreInstrumentation()
                        .SetSampler(new TraceIdRatioBasedSampler(telemetrySettings.SamplingRatio));

                    if (Uri.TryCreate(telemetrySettings.OtlpEndpoint, UriKind.Absolute, out var otlpUri))
                    {
                        _logger.Information("Adding OTLP exporter for tracing: {OtlpEndpoint}", telemetrySettings.OtlpEndpoint);
                        tracing.AddOtlpExporter(options =>
                        {
                            options.Endpoint = otlpUri;
                            options.Protocol = OtlpExportProtocol.Grpc;
                        });
                    }
                }

            })
            .WithMetrics(metrics =>
            {
                if (telemetrySettings.EnableMetrics)
                {
                    _logger.Information("Configuring OpenTelemetry metrics");

                    metrics
                        .AddAspNetCoreInstrumentation()
                        .AddHttpClientInstrumentation()
                        .AddProcessInstrumentation()
                        .AddPrometheusExporter()
                        .AddRuntimeInstrumentation();

                    if (Uri.TryCreate(telemetrySettings.OtlpEndpoint, UriKind.Absolute, out var otlpUri))
                    {
                        _logger.Information("Adding OTLP exporter for metrics: {OtlpEndpoint}", telemetrySettings.OtlpEndpoint);
                       
                        //metrics.AddOtlpExporter(options =>
                        //{
                        //    options.Endpoint = otlpUri;
                        //    options.Protocol = OtlpExportProtocol.Grpc;
                        //});
                    }
                }
            })
            .WithLogging(logging =>
            {
                if (telemetrySettings.EnableLogging)
                {
                    if (Uri.TryCreate(telemetrySettings.OtlpEndpoint, UriKind.Absolute, out var otlpUri))
                    {
                        _logger.Information("Adding OTLP exporter for logging: {OtlpEndpoint}", telemetrySettings.OtlpEndpoint);
                        logging.AddOtlpExporter(options =>
                        {
                            options.Endpoint = otlpUri;
                            options.Protocol = OtlpExportProtocol.Grpc;
                        });
                    }
                }
            });
        return services;
    }

    public static IApplicationBuilder UsePrometheusExporter(this WebApplication app, IConfiguration config)
    {
        app.MapPrometheusScrapingEndpoint();

        return app;
    }
}
