using Template.Domain.Common.Interfaces;

namespace Template.Domain.Interfaces.Caching;

/// <summary>
/// Интерфейс сервиса для работы с кешем
/// </summary>
public interface ICacheService : IScopedService
{
    /// <summary>
    /// Получить значение из кеша или создать его, если не существует
    /// </summary>
    /// <typeparam name="T">Тип кешируемых данных</typeparam>
    /// <param name="key">Ключ кеша</param>
    /// <param name="factory">Фабрика для создания значения, если оно отсутствует в кеше</param>
    /// <param name="expiry">Время жизни записи в кеше (по умолчанию 1 час)</param>
    /// <param name="cancellationToken">Токен отмены</param>
    /// <returns>Значение из кеша или созданное фабрикой</returns>
    Task<T> GetOrCreateAsync<T>(
        string key,
        Func<CancellationToken, Task<T>> factory,
        TimeSpan? expiry = null,
        CancellationToken cancellationToken = default) where T : class;

    /// <summary>
    /// Получить значение из кеша или создать его с поддержкой тегов
    /// </summary>
    /// <typeparam name="T">Тип кешируемых данных</typeparam>
    /// <param name="key">Ключ кеша</param>
    /// <param name="factory">Фабрика для создания значения</param>
    /// <param name="tags">Теги для кеширования</param>
    /// <param name="expiry">Время жизни записи в кеше</param>
    /// <param name="cancellationToken">Токен отмены</param>
    /// <returns>Значение из кеша или созданное фабрикой</returns>
    Task<T> GetOrCreateAsync<T>(
        string key,
        string[] tags,
        Func<CancellationToken, Task<T>> factory,
        TimeSpan? expiry = null,
        CancellationToken cancellationToken = default) where T : class; 

    /// <summary>
    /// Удалить запись из кеша
    /// </summary>
    /// <param name="key">Ключ кеша</param>
    /// <param name="cancellationToken">Токен отмены</param>
    Task RemoveAsync(string key, CancellationToken cancellationToken = default); 

    /// <summary>
    /// Удалить все записи кеша по множественным тегам
    /// </summary>
    /// <param name="tags">Теги для удаления</param>
    /// <param name="cancellationToken">Токен отмены</param>
    Task RemoveAsync(string[] tags, CancellationToken cancellationToken = default);
}
