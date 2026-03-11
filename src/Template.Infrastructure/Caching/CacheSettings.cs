namespace Template.Infrastructure.Caching;

public class CacheSettings
{
    public bool UseDistributedCache { get; set; }
    public bool PreferRedis { get; set; }
    public string? ConnectionString { get; set; }
    public double Expiration { get; internal set; }
    public string ServiceName { get; set; } = "FusionCacheService";
}
