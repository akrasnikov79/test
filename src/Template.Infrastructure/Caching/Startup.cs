using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Serilog;
using StackExchange.Redis;
using Template.Domain.Common.Interfaces;
using Template.Domain.Interfaces.Caching;
using ZiggyCreatures.Caching.Fusion;

namespace Template.Infrastructure.Caching;

public static class Startup
{
    private static readonly ILogger _logger = Log.ForContext(typeof(Startup));

    /// <summary>
    /// Настройки FusionCache
    /// Fail-Safe (возврат старого значения, если источник упал или завис);
    /// Jitter (рандомное смещение TTL, чтобы разгрузить систему при массовых обновлениях);
    /// Circuit Breaker (автоотключение источника при ошибках).
    /// FailSafeMaxDuration(максимум "старое" значение будет жить ещё 2 часа)
    /// FailSafeThrottleDuration(если источник часто падает, кэш не будет дергать его чаще, чем раз в 30 секунд)
    /// WithRedisBackplane(sp => sp.GetRequiredService<IConnectionMultiplexer>()) -> автоматически удалится и в других нодах кластера
    /// </summary>
    /// <param name="services"></param>
    /// <param name="config"></param>
    /// <returns></returns>
    /// <exception cref="Exception"></exception>
    internal static IServiceCollection AddCaching(this IServiceCollection services, IConfiguration config)
    {
        _logger.Information("Caching - Starting caching services registration...");

        services.Configure<CacheSettings>(config.GetSection(nameof(CacheSettings)));

        var settings = config.GetSection(nameof(CacheSettings)).Get<CacheSettings>();

        if (settings == null)
        {
            _logger.Warning("CacheSettings is not configured, using default settings.");
            return services;
        }

        switch (settings!.UseDistributedCache)
        {
            // Для FusionCache L2
            case true when settings.PreferRedis:

                if (string.IsNullOrEmpty(settings.ConnectionString))
                {
                    throw new Exception("Redis ConnectionString is not configured.");
                }

                // регистрация ConnectionMultiplexer как Singleton
                // нужна для backplane для FusionCache
                // нужна прямой доступ к Redis (очереди, ключи)
                services.AddSingleton<IConnectionMultiplexer>(sp =>
                {
                    ConfigurationOptions configuration = ConfigurationOptions.Parse(settings.ConnectionString, true);
                    configuration.AbortOnConnectFail = false; //  не роняем сервис при старте
                    return ConnectionMultiplexer.Connect(configuration);
                });

                services.AddStackExchangeRedisCache(options =>
                {
                    options.Configuration = settings.ConnectionString;
                    options.InstanceName = settings.ServiceName; // префикс для ключей (удобно разделять окружения)
                    options.ConfigurationOptions = new ConfigurationOptions()
                    {
                        AbortOnConnectFail = true,
                        EndPoints = { settings.ConnectionString }
                    };
                });

                services
                    .AddFusionCache()
                    .TryWithAutoSetup()
                    .WithDefaultEntryOptions(options => DefaultL2Options());
                    //.WithDistributedCache(sp => sp.GetRequiredService<IDistributedCache>()); 

                //TODO - добавить условие в options
                services.AddTransient(typeof(IQueueService<>), typeof(RedisQueueService<>));
                break;

            case false:
                services.AddMemoryCache(); // Для FusionCache L1 
                services
                    .AddFusionCache()
                    .TryWithAutoSetup()
                    .WithDefaultEntryOptions(options => DefaultL1Options());
                break;

            default:
                _logger.Information("Caching - No distributed cache configured, skipping cache setup");
                break;
        }

        // Регистрация сервиса генерации ключей кеша
        services.AddScoped<ICacheKeyService, CacheKeyService>();
        return services;
    }


    private static FusionCacheEntryOptions DefaultL1Options() => new FusionCacheEntryOptions
    {
        Duration = TimeSpan.FromMinutes(5),  // короткий TTL для памяти
        IsFailSafeEnabled = true,
        FailSafeMaxDuration = TimeSpan.FromMinutes(15),
        FailSafeThrottleDuration = TimeSpan.FromSeconds(10),
        JitterMaxDuration = TimeSpan.FromSeconds(10),
        Size = 1,
        Priority = CacheItemPriority.High
    };

    private static FusionCacheEntryOptions DefaultL2Options() => new FusionCacheEntryOptions
    {
        Duration = TimeSpan.FromHours(1),  // более длинный TTL для Redis
        IsFailSafeEnabled = true,
        FailSafeMaxDuration = TimeSpan.FromHours(2),
        FailSafeThrottleDuration = TimeSpan.FromSeconds(30),
        JitterMaxDuration = TimeSpan.FromSeconds(30),
        Size = 1,
        Priority = CacheItemPriority.Normal
    };
}