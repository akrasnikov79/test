using Microsoft.Extensions.Logging;
using StackExchange.Redis;
using Template.Domain.Common.Interfaces;

namespace Template.Infrastructure.Caching;

/// <summary>
/// Реализация сервиса очереди для Redis
/// </summary>
/// <typeparam name="T">Тип данных в очереди</typeparam>
public class RedisQueueService<T> : IQueueService<T> where T : class
{
    private const string SYNC_QUEUE_PREFIX = "sync_queue";

    private readonly IDatabase _redis;
    private readonly ILogger<RedisQueueService<T>> _logger;

    public RedisQueueService(IConnectionMultiplexer redis, ILogger<RedisQueueService<T>> logger)
    {
        ArgumentNullException.ThrowIfNull(redis);
        _redis = redis.GetDatabase();
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<string?> GetOrDefaultAsync(string queueName, CancellationToken cancellationToken = default)
    {
        var key = $"{SYNC_QUEUE_PREFIX}:{queueName}";
        var value = await _redis.ListLeftPopAsync(key);

        if (!value.HasValue)
        {
            return default;
        }

        var result = value.ToString();

        return result;
    } 

    public async Task EnqueueAsync(string queueName, string item, CancellationToken cancellationToken = default)
    {
        var key = $"{SYNC_QUEUE_PREFIX}:{queueName}";

        await _redis.ListRightPushAsync(key, item);
    }
}
