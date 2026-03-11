namespace Template.Infrastructure.Logging;

public class LoggerSettings
{
    public string AppName { get; set; } = "default";
    //public string ElasticSearchUrl { get; set; } = string.Empty;
    //public string ElasticUsername { get; set; } = string.Empty;
    //public string ElasticPassword { get; set; } = string.Empty;
    public bool WriteToFile { get; set; } = false;
    public bool StructuredConsoleLogging { get; set; } = false;
    public string MinimumLogLevel { get; set; } = "Information";
}
