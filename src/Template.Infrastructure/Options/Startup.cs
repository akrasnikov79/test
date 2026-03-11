using Microsoft.Extensions.Configuration;

namespace Template.Infrastructure.Options;

public static class Startup
{
    public static IConfigurationBuilder AddMongoConfiguration(
               this IConfigurationBuilder builder,
               string connectionString,
               string database,
               string collection)
    {
        builder.Add(new MongoConfigurationSource(connectionString, database, collection));
        return builder;
    }
}
