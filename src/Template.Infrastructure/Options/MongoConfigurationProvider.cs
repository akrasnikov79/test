using Microsoft.Extensions.Configuration;
using MongoDB.Bson;
using MongoDB.Driver;


namespace Template.Infrastructure.Options; 

public class MongoConfigurationProvider : ConfigurationProvider
{
    private readonly string _connectionString;
    private readonly string _database;
    private readonly string _collection;

    public MongoConfigurationProvider(string connectionString, string database, string collection)
    {
        ArgumentException.ThrowIfNullOrEmpty(connectionString);
        ArgumentException.ThrowIfNullOrEmpty(database);
        ArgumentException.ThrowIfNullOrEmpty(collection);

        _connectionString = connectionString;
        _database = database;
        _collection = collection;
    }

    public override void Load()
    {
        var client = new MongoClient(_connectionString);
        var db = client.GetDatabase(_database);
        var coll = db.GetCollection<BsonDocument>(_collection);

        var docs = coll.Find(FilterDefinition<BsonDocument>.Empty).ToList();

        foreach (var doc in docs)
        {
            foreach (var element in doc.Elements)
            {
                if (element.Value.IsBsonDocument)
                { 
                    foreach (var inner in element.Value.AsBsonDocument.Elements)
                    {
                        Data[$"{element.Name}:{inner.Name}"] = inner.Value.ToString();
                    }

                    continue;
                } 
                Data[element.Name] = element.Value.ToString();
            }
        }
    }
}

