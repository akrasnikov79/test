using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Logging;
using Template.Domain.Common.Interfaces;
using Template.Domain.Interfaces.Caching;

namespace Template.Infrastructure.Persistence.Interceptor;

/// <summary>
/// Interceptor для автоматической инвалидации кеша при изменении сущностей с маркером ICacheInvalidation
/// </summary>
public class CacheInvalidationInterceptor : SaveChangesInterceptor
{
    private readonly ICacheService _cacheService;
    private readonly ILogger<CacheInvalidationInterceptor> _logger;

    public CacheInvalidationInterceptor(ICacheService cacheService, ILogger<CacheInvalidationInterceptor> logger)
    {
        _cacheService = cacheService ?? throw new ArgumentNullException(nameof(cacheService));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public override async ValueTask<InterceptionResult<int>> SavingChangesAsync(
                DbContextEventData eventData,
                InterceptionResult<int> result,
                CancellationToken cancellationToken = default)
    {
        if (eventData.Context != null)
        {
            await InvalidateAsync(eventData.Context, cancellationToken);
        }
        return await base.SavingChangesAsync(eventData, result, cancellationToken);
    }

    private async Task InvalidateAsync(DbContext context, CancellationToken cancellationToken)
    {
        var entries = context.ChangeTracker.Entries()
                    .Where(e => e.Entity is ICacheable &&
                               (e.State == EntityState.Modified ||
                                e.State == EntityState.Deleted ||
                                e.State == EntityState.Added))
                    .ToList();

        if (entries.Count == 0)
        {
            return;
        }

        var tags = new HashSet<string>();

        foreach (var entry in entries)
        {
            try
            {
                if (entry.Entity is ICacheable cacheable)
                {
                    foreach (var tag in cacheable.GetTags())
                    {
                        tags.Add(tag);
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при получении тегов для инвалидации кеша сущности {EntityType}", entry.GetType().Name);
            }
        }
        await _cacheService.RemoveAsync(tags.ToArray(), cancellationToken); 
    }
}
