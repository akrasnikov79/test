using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Template.Infrastructure.Persistence.Context;

namespace Template.Infrastructure.Persistence.Initialization;

public class DesignTimePaymentContextFactory : IDesignTimeDbContextFactory<PostgresDbContext>
{
    public PostgresDbContext CreateDbContext(string[] args)
    {
        AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);


        var builder = new DbContextOptionsBuilder<PostgresDbContext>();
        builder.UseNpgsql("Host=localhost;Port=5433;Database=mfb-admin;Username=admin;Password=admin;Pooling=true;Minimum Pool Size=0;Maximum Pool Size=20;");

        return new PostgresDbContext(builder.Options);
    }
}
