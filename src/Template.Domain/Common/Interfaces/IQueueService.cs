namespace Template.Domain.Common.Interfaces;

/// <summary>
/// Интерфейс для работы с очередью сообщений
/// </summary>
/// <typeparam name="T">Тип данных в очереди</typeparam>
public interface IQueueService<T> where T : class
{
    /// <summary>
    /// Получить следующий элемент из очереди
    /// </summary>
    /// <param name="queueName">Название очереди</param>
    /// <param name="cancellationToken">Токен отмены</param>
    /// <returns>Элемент из очереди или null если очередь пуста</returns>
    Task<string?> GetOrDefaultAsync(string queueName, CancellationToken cancellationToken = default);

    /// <summary>
    /// Добавить элемент в очередь
    /// </summary>
    /// <param name="queueName">Название очереди</param>
    /// <param name="item">Элемент для добавления</param>
    /// <param name="cancellationToken">Токен отмены</param>
    Task EnqueueAsync(string queueName, string item, CancellationToken cancellationToken = default);
} 
