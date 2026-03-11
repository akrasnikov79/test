using Template.Domain.Common.Interfaces;

namespace Template.Infrastructure.Persistence.Initialization;

internal interface IDatabaseInitializer : ITransientService
{
    Task InitializeDatabasesAsync(CancellationToken cancellationToken);
    Task InitializeApplicationDbAsync(CancellationToken cancellationToken);
}
