namespace Template.Infrastructure.BackgroundJobs.Settings;

public class HangfireConfigurationSettings
{ 
    public HangfireSyncSettings DymmySync { get; set; } = new();
}
