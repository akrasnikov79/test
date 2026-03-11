using Template.Domain.Common.Interfaces;

namespace Template.Domain.Interfaces.Caching;

/// <summary>
/// Интерфейс для маппинга ID между сущностями в Redis
/// </summary>
public interface IForeignKeyMapper : IScopedService
{
    /// <summary>
    /// Сохраняет маппинг Source ID -> Target ID
    /// </summary>
    /// <typeparam name="T">Тип Source ID</typeparam>
    /// <typeparam name="P">Тип Target ID</typeparam>
    /// <param name="entityType">Тип сущности для формирования ключа</param>
    /// <param name="sourceId">Source ID</param>
    /// <param name="targetId">Target ID</param>
    /// <param name="expiry">Время жизни кеша (по умолчанию 24 часа)</param>
    Task SetAsync<T, P>(Type entityType, T sourceId, P targetId, TimeSpan? expiry = null);

    /// <summary>
    /// Получает Target ID по Source ID
    /// </summary>
    /// <typeparam name="T">Тип Source ID</typeparam>
    /// <typeparam name="P">Тип Target ID</typeparam>
    /// <param name="entityType">Тип сущности для формирования ключа</param>
    /// <param name="sourceId">Source ID</param>
    /// <returns>Target ID</returns>
    /// <exception cref="InvalidOperationException">Если маппинг не найден или не может быть преобразован</exception>
    Task<P> GetAsync<T, P>(Type entityType, T sourceId);

    /// <summary>
    /// Получает Target ID по Source ID, возвращает значение по умолчанию если маппинг не найден
    /// </summary>
    /// <typeparam name="T">Тип Source ID</typeparam>
    /// <typeparam name="P">Тип Target ID</typeparam>
    /// <param name="entityType">Тип сущности для формирования ключа</param>
    /// <param name="sourceId">Source ID</param>
    /// <returns>Target ID или значение по умолчанию если маппинг не найден</returns>
    Task<P?> GetOrDefaultAsync<T, P>(Type entityType, T sourceId);

    /// <summary>
    /// Получает список ID ролей для организации
    /// </summary>
    /// <param name="organizationId">ID организации</param>
    /// <returns>Список ID ролей</returns>
    Task<List<int>> GetRoleIdsForOrganizationAsync(int organizationId);
} 
