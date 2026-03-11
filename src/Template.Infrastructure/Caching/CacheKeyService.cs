using Template.Domain.Interfaces.Caching;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace Template.Infrastructure.Caching;

public class CacheKeyService : ICacheKeyService
{

    public string Get<T>(string serviceName, T entity) where T : notnull
    {
        var key = GenerateHash(entity);
        
        var hashString = Convert.ToHexString(key);
        return $"{serviceName}:{typeof(T).Name}:{hashString}";
    }

    private static byte[] GenerateHash<T>(T entity)
    {
        var json = JsonSerializer.Serialize(entity);
        return SHA256.HashData(Encoding.UTF8.GetBytes(json));
    }

}
