using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Template.Domain.Interfaces.Caching;
using ZiggyCreatures.Caching.Fusion;

namespace Template.Infrastructure.Caching;

/// <summary>
/// Реализация кеш-сервиса с использованием FusionCache.
/// Обеспечивает многоуровневое кеширование (L1: Memory + L2: Redis) с дополнительными возможностями.
/// </summary>
public class FusionCacheService : ICacheService
{
    private readonly IFusionCache _fusionCache;
    private readonly ILogger<FusionCacheService> _logger;

    /// <summary>
    /// Инициализирует новый экземпляр класса <see cref="FusionCacheService"/>.
    /// </summary>
    /// <param name="fusionCache">Экземпляр IFusionCache для работы с кешем.</param>
    /// <param name="logger">Экземпляр ILogger для логирования.</param>
    /// <param name="keyService">Экземпляр ICacheKeyService для генерации ключей кеша.</param>
    /// <param name="cacheSettings">Настройки кеша.</param>
    /// <exception cref="ArgumentNullException">Вызывается, если любой из входных параметров равен null.</exception>
    public FusionCacheService(
                IFusionCache fusionCache,
                ILogger<FusionCacheService> logger)
    {
        _fusionCache = fusionCache ?? throw new ArgumentNullException(nameof(fusionCache));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <summary>
    /// Получает или создает значение в кеше.
    /// </summary>
    /// <typeparam name="T">Тип кешируемых данных.</typeparam>
    /// <param name="key">Ключ кеша.</param>
    /// <param name="factory">Фабрика для создания значения, если оно отсутствует в кеше.</param>
    /// <param name="expiry">Время жизни записи в кеше (по умолчанию 1 час).</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    /// <returns>Значение из кеша или созданное фабрикой.</returns>
    public async Task<T> GetOrCreateAsync<T>(string key,
                    Func<CancellationToken, Task<T>> factory,
                    TimeSpan? expiry = null,
                    CancellationToken cancellationToken = default) where T : class
    {
        ArgumentNullException.ThrowIfNull(key);
        ArgumentNullException.ThrowIfNull(factory);

        var defaultExpiry = expiry ?? TimeSpan.FromHours(1);

        var result = await _fusionCache.GetOrSetAsync<T>(
            key,
            async (ctx, ct) =>
            {
                return await factory(ct);
            },
            options =>
            {
                options.SetDuration(defaultExpiry);
                options.SetFailSafe(true, TimeSpan.FromHours(2));
                options.SetJittering(TimeSpan.FromSeconds(30));
            },
            cancellationToken);

        return result;
    }

    /// <summary>
    /// Получает или создает значение в кеше с поддержкой тегов.
    /// </summary>
    /// <typeparam name="T">Тип кешируемых данных.</typeparam>
    /// <param name="key">Ключ кеша.</param>
    /// <param name="factory">Фабрика для создания значения.</param>
    /// <param name="tags">Теги для кеширования.</param>
    /// <param name="expiry">Время жизни записи в кеше.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    /// <returns>Значение из кеша или созданное фабрикой.</returns>
    public async Task<T> GetOrCreateAsync<T>(
            string key,
            string[] tags,
            Func<CancellationToken, Task<T>> factory, 
            TimeSpan? expiry = null,
            CancellationToken cancellationToken = default) where T : class
    {
        ArgumentNullException.ThrowIfNull(key);
        ArgumentNullException.ThrowIfNull(factory);
        ArgumentNullException.ThrowIfNull(tags);

        var defaultExpiry = expiry ?? TimeSpan.FromHours(1);

        var result = await _fusionCache.GetOrSetAsync<T>(
            key,
            async (ctx, ct) =>
            {
                return await factory(ct);
            },
            options =>
            {
                options.SetDuration(defaultExpiry);
                options.SetFailSafe(true, TimeSpan.FromHours(2));
                options.SetJittering(TimeSpan.FromSeconds(30));
            },
            tags: tags,
            cancellationToken);

        return result;
    }
    
    /// <summary>
    /// Удаляет запись из кеша.
    /// </summary> 
    /// <param name="key">Ключ кеша.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    public async Task RemoveAsync(string key, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(key);

        await _fusionCache.RemoveAsync(key, token: cancellationToken);
    }

    /// <summary>
    /// Удаляет все записи кеша по множественным тегам.
    /// </summary>
    /// <param name="tags">Теги для удаления.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    public async Task RemoveAsync(string[] tags, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(tags);

        await _fusionCache.RemoveByTagAsync(tags, token: cancellationToken);
    }
}
