namespace Template.Infrastructure.OpenApi;

public class SwaggerSettings
{
    public bool Enable { get; set; }
    public required string Title { get; set; }
    public required string Version { get; set; }
    public required string Description { get; set; }
    public required string ContactName { get; set; }
    public required string ContactEmail { get; set; }
    public string? ContactUrl { get; set; }
    public required bool License { get; set; }
    public required string LicenseName { get; set; }
    public string? LicenseUrl { get; set; }
}
