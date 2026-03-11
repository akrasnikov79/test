namespace Template.Infrastructure.Observability;

public class OpenTelemetrySettings
{
    public string ServiceName { get; set; } = "Template-Project";
    public string ServiceVersion { get; set; } = "1.0.0";
    public string PrometeusEndpoint { get; set; } = string.Empty;
    public bool EnableTracing { get; set; } = false;
    public bool EnableMetrics { get; set; } = false;
    public bool EnableLogging { get; set; } = false;
    public string OtlpEndpoint { get; set; } = string.Empty;
    public double SamplingRatio { get; set; } = 1.0;
} 
