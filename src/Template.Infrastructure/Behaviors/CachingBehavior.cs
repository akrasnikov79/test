using MediatR;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Template.Domain.Common.Interfaces;
using Template.Domain.Interfaces.Caching;
using Template.Infrastructure.Caching;

namespace Template.Infrastructure.Behaviors;

public class CachingBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse> where TRequest : notnull where TResponse : class
{ 
    private readonly ICacheService _cacheService;
    private readonly ICacheKeyService _keyService;
    private readonly CacheSettings _settings;
    private readonly ILogger _logger;

    public CachingBehavior(
        ICacheService cacheService,
        ICacheKeyService keyService,
        ILogger<TResponse> logger, 
        IOptions<CacheSettings> settings)
    { 
        ArgumentNullException.ThrowIfNull(settings);
        _cacheService = cacheService ?? throw new ArgumentNullException(nameof(cacheService));
        _keyService = keyService ?? throw new ArgumentNullException(nameof(keyService));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _settings = settings?.Value ?? throw new ArgumentNullException(nameof(settings));
    }

    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    { 
        if (request is ICacheable cacheable)
        {
            var expiry = TimeSpan.FromHours(_settings.Expiration);
            var tags = cacheable.GetTags();
            var key = _keyService.Get(_settings.ServiceName, request);

            var result = await _cacheService.GetOrCreateAsync(
                            key,
                            tags,
                            async ct => await next(), 
                            expiry,
                            cancellationToken);

            return result ?? await next();
        } 
        return await next().ConfigureAwait(false);
    }
}
