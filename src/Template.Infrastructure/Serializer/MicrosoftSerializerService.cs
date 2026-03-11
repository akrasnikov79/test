using Template.Domain.Common.Interfaces;
using System.Text.Json;


namespace Template.Infrastructure.Serializer;

public class MicrosoftSerializerService : ISerializerService
{

    public string Serialize<T>(T obj)
    {
        return JsonSerializer.Serialize(obj);

    } 

    public T Deserialize<T>(string text) where T : class
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            throw new ArgumentNullException(nameof(text), "Text parameter cannot be null or whitespace for required deserialization");
        }

        var result = JsonSerializer.Deserialize<T>(text);
        
        if (result == null)
        {
            throw new InvalidOperationException($"Deserialization result cannot be null for required type {typeof(T).Name}");
        }

        return result;
    }
}
