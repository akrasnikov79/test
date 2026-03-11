using Microsoft.Extensions.Options;
using Npgsql;
using Template.Infrastructure.Common;
using Template.Infrastructure.Persistence.Configuration;
using Template.Infrastructure.Persistence.ConnectionString.Interfaces;

namespace Template.Infrastructure.Persistence.ConnectionString;

public class ConnectionStringSecurer : IConnectionStringSecurer
{
    private const string HiddenValueDefault = "*******";
    private readonly PostgresDatabaseSettings _dbSettings;

    public ConnectionStringSecurer(IOptions<PostgresDatabaseSettings> dbSettings) =>
        _dbSettings = dbSettings.Value;

    public string? MakeSecure(string? connectionString, string? dbProvider)
    {
        if (connectionString == null || string.IsNullOrEmpty(connectionString))
        {
            return connectionString;
        }

        if (string.IsNullOrWhiteSpace(dbProvider))
        {
            dbProvider = _dbSettings.DBProvider;
        }

        return dbProvider?.ToLower() switch
        {
            DbProviderKeys.Npgsql => MakeSecureNpgsqlConnectionString(connectionString),
            _ => connectionString
        };
    }

    private static string MakeSecureNpgsqlConnectionString(string connectionString)
    {
        var builder = new NpgsqlConnectionStringBuilder(connectionString);

        if (!string.IsNullOrEmpty(builder.Password))
        {
            builder.Password = HiddenValueDefault;
        }

        if (!string.IsNullOrEmpty(builder.Username))
        {
            builder.Username = HiddenValueDefault;
        }

        return builder.ToString();
    }
}
