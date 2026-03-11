namespace Template.Domain.Common.Interfaces;

/// <summary>
/// Generic accessor interface for accessing configuration settings
/// </summary>
/// <typeparam name="TSettings">Type of settings to access</typeparam>
public interface ISettingsAccessor<out TSettings> : ISingletonService where TSettings : class
{
    /// <summary>
    /// Gets the current settings value
    /// </summary>
    TSettings Current { get; }
}

