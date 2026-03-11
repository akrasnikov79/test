using MongoDB.Bson;

namespace Template.Infrastructure.Options;

/// <summary>
/// Utility class for flattening BSON documents into key-value pairs
/// compatible with .NET Configuration format (Section:Subsection:Key=Value)
/// </summary>
public static class BsonFlattener
{
    private const char KeySeparator = ':';

    /// <summary>
    /// Flattens a BsonDocument into a dictionary with hierarchical keys
    /// </summary>
    /// <param name="document">The BSON document to flatten</param>
    /// <param name="keyPrefix">Optional prefix for all keys</param>
    /// <returns>Dictionary with flattened key-value pairs</returns>
    /// <exception cref="ArgumentNullException">Thrown when document is null</exception>
    public static IDictionary<string, string> FlattenBson(BsonDocument document, string keyPrefix = "")
    {
        ArgumentNullException.ThrowIfNull(document);

        var result = new Dictionary<string, string>();
        BsonRecursive(document, keyPrefix, result);
        return result;
    }

    /// <summary>
    /// Recursive helper method for flattening BSON values
    /// </summary>
    private static void BsonRecursive(BsonDocument document, string currentPath, IDictionary<string, string> result)
    {
        foreach (var element in document.Elements)
        {
            var key = BuildKey(currentPath, element.Name);
            BsonValue(element.Value, key, result);
        }
    }

    /// <summary>
    /// Processes individual BSON values based on their type
    /// </summary>
    private static void BsonValue(BsonValue value, string key, IDictionary<string, string> result)
    {
        switch (value.BsonType)
        {
            case BsonType.Document:
                BsonRecursive(value.AsBsonDocument, key, result);
                break;

            case BsonType.Array:
                BsonArray(value.AsBsonArray, key, result);
                break;

            case BsonType.Null:
                result[key] = string.Empty;
                break;

            default:
                result[key] = ToString(value);
                break;
        }
    }

    /// <summary>
    /// Processes BSON arrays with indexed keys
    /// </summary>
    private static void BsonArray(BsonArray array, string baseKey, IDictionary<string, string> result)
    {
        for (int i = 0; i < array.Count; i++)
        {
            var key = BuildKey(baseKey, i.ToString());
            BsonValue(array[i], key, result);
        }
    }

    /// <summary>
    /// Builds hierarchical key path
    /// </summary>
    private static string BuildKey(string parent, string child)
    {
        return string.IsNullOrEmpty(parent) ? child : $"{parent}{KeySeparator}{child}";
    }

    /// <summary>
    /// Converts BSON value to string with special handling for specific types
    /// </summary>
    private static string ToString(BsonValue value)
    {
        return value.BsonType switch
        {
            BsonType.Boolean => value.AsBoolean.ToString().ToLowerInvariant(),
            BsonType.DateTime => value.ToUniversalTime().ToString("O"), // ISO 8601 format
            BsonType.Double => value.AsDouble.ToString("G17"), // Full precision
            BsonType.Int32 => value.AsInt32.ToString(),
            BsonType.Int64 => value.AsInt64.ToString(),
            BsonType.ObjectId => value.AsObjectId.ToString(),
            BsonType.String => value.AsString,
            _ => value.ToString() ?? string.Empty
        };
    }
}

/// <summary>
/// Extension methods for convenient BSON flattening
/// </summary>
public static class BsonDocumentExtensions
{
    /// <summary>
    /// Extension method to flatten BsonDocument directly
    /// </summary>
    public static IDictionary<string, string> Flatten(this BsonDocument document, string keyPrefix = "")
    {
        return BsonFlattener.FlattenBson(document, keyPrefix);
    }
}