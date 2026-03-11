using Microsoft.Extensions.Configuration;

namespace Template.Infrastructure.Options;

public class MongoConfigurationSource : IConfigurationSource
{
    private readonly string _connectionString;
    private readonly string _database;
    private readonly string _collection;

    public MongoConfigurationSource(string connectionString, string database, string collection)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);
        ArgumentException.ThrowIfNullOrWhiteSpace(database);
        ArgumentException.ThrowIfNullOrWhiteSpace(collection);

        _connectionString = connectionString;
        _database = database;
        _collection = collection;
    }

    public IConfigurationProvider Build(IConfigurationBuilder builder)
    {
        return new MongoConfigurationProvider(_connectionString, _database, _collection);
    }
}
