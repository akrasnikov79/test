namespace Template.Infrastructure.BackgroundJobs.Settings;

public class HangfireStorageSettings
{
    public bool UseMemoryStorage { get; set; } = false;
    public string? StorageProvider { get; set; }
    public string? ConnectionString { get; set; }
}
