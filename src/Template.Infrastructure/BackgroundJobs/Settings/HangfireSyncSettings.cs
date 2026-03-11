namespace Template.Infrastructure.BackgroundJobs.Settings;

public class HangfireSyncSettings
{
    public string Schedule { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int BatchSize { get; set; }
    public int TimeoutMinutes { get; set; }
    public int RetryAttempts { get; set; }
    public bool Enabled { get; set; }
}
