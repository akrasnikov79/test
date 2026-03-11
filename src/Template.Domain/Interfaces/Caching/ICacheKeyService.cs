using Template.Domain.Common.Interfaces;

namespace Template.Domain.Interfaces.Caching;

/// <summary>
/// 
/// </summary>
public interface ICacheKeyService : IScopedService
{
    /// <summary>
    /// 
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="serviceName"></param>
    /// <param name="entity"></param>
    /// <returns></returns>
    public string Get<T>(string serviceName, T entity) where T : notnull;
}
