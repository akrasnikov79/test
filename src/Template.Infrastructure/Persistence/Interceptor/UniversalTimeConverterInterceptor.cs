using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Logging;

namespace Template.Infrastructure.Persistence.Interceptor;

public class UniversalTimeConverterInterceptor : SaveChangesInterceptor
{
    private readonly ILogger<UniversalTimeConverterInterceptor> _logger;

    public UniversalTimeConverterInterceptor(ILogger<UniversalTimeConverterInterceptor> logger)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData,
        InterceptionResult<int> result,
        CancellationToken cancellationToken = default)
    {
        NormalizeDates(eventData.Context);
        return base.SavingChangesAsync(eventData, result, cancellationToken);
    }

    public override InterceptionResult<int> SavingChanges(
        DbContextEventData eventData,
        InterceptionResult<int> result)
    {
        NormalizeDates(eventData.Context);
        return base.SavingChanges(eventData, result);
    }

    private void NormalizeDates(DbContext? context)
    {
        if (context == null) return;

        foreach (var entry in context.ChangeTracker.Entries())
        {
            if (entry.State == EntityState.Added || entry.State == EntityState.Modified)
            {
                foreach (var prop in entry.Properties)
                {
                    if (prop.Metadata.ClrType == typeof(DateTime) || prop.Metadata.ClrType == typeof(DateTime?))
                    {
                        if (prop.CurrentValue is DateTime dt)
                        {
                            var normalized = Normalize(dt);
                            if (normalized != dt)
                            {
                                prop.CurrentValue = normalized;
                            }
                        }
                    }
                }
            }
        }
    }

    private DateTime Normalize(DateTime date)
    {
        return date.Kind switch
        {
            DateTimeKind.Unspecified => DateTime.SpecifyKind(date, DateTimeKind.Utc),
            DateTimeKind.Local => date.ToUniversalTime(),
            _ => date // уже UTC
        };
    }
}
