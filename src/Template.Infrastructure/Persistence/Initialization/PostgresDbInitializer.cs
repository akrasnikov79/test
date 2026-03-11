using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Template.Domain.Common.Interfaces;
using Template.Infrastructure.Persistence.Context;

namespace Template.Infrastructure.Persistence.Initialization;

internal class PostgresDbInitializer : ITransientService
{
    private readonly PostgresDbContext _dbContext;
    private readonly ILogger<PostgresDbInitializer> _logger;

    public PostgresDbInitializer(PostgresDbContext dbContext, ILogger<PostgresDbInitializer> logger)
    {
        _dbContext = dbContext;
        _logger = logger;
    }

    public async Task InitializeAsync(CancellationToken cancellationToken)
    {
        if (_dbContext.Database.GetMigrations().Any())
        {
            if ((await _dbContext.Database.GetPendingMigrationsAsync(cancellationToken)).Any())
            {
                _logger.LogInformation("Applying Migrations.");
                await _dbContext.Database.MigrateAsync(cancellationToken);
            }

            if (await _dbContext.Database.CanConnectAsync(cancellationToken))
            {
                _logger.LogInformation("Connection Database Succeeded.");


            }
        }
    }
}
