namespace Template.Infrastructure.Options;

public enum OptionsLifetime
{
    /// <summary>
    /// Use IOptions&lt;T&gt; to get settings that are loaded once at startup and do not change.
    /// </summary>
    Singleton,

    /// <summary>
    /// Use IOptionsMonitor&lt;T&gt; to get settings that can be reloaded if the underlying configuration changes.
    /// В appsettings.json или другом провайдере включено reloadOnChange: true.
    /// </summary>
    Monitor,

    /// <summary>
    /// Use IOptionsSnapshot&lt;T&gt; to get settings that are reloaded on each scope (e.g., per web request).
    /// В appsettings.json или другом провайдере включено reloadOnChange: true.
    /// </summary>
    Snapshot
}
