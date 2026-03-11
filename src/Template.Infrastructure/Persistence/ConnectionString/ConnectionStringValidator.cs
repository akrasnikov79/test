using Microsoft.Extensions.Logging;
using Npgsql;
using Template.Infrastructure.Common;
using Template.Infrastructure.Persistence.Configuration;
using Template.Infrastructure.Persistence.ConnectionString.Interfaces;

namespace Template.Infrastructure.Persistence.ConnectionString;

internal class ConnectionStringValidator : IConnectionStringValidator
{
    private readonly PostgresDatabaseSettings _dbSettings;
    private readonly ILogger<ConnectionStringValidator> _logger;

    public ConnectionStringValidator(PostgresDatabaseSettings dbSettings, ILogger<ConnectionStringValidator> logger)
    {
        ArgumentNullException.ThrowIfNull(dbSettings);
        _dbSettings = dbSettings;
        _logger = logger??throw new ArgumentNullException(nameof(logger));
    }

    public bool TryValidate(string connectionString, string? dbProvider = null)
    {
        if (string.IsNullOrWhiteSpace(dbProvider))
        {
            dbProvider = _dbSettings.DBProvider;
        }

        try
        {
            switch (dbProvider?.ToLowerInvariant())
            {
                case DbProviderKeys.Npgsql:
                    var postgresqlcs = new NpgsqlConnectionStringBuilder(connectionString);
                    break;
            }

            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError($"Connection String Validation Exception : {ex.Message}");
            return false;
        }
    }
}
