using Template.Domain.Common.Interfaces;

namespace Template.Infrastructure.Persistence.ConnectionString.Interfaces;

public interface IConnectionStringValidator : ITransientService
{
    bool TryValidate(string connectionString, string? dbProvider = null);
}
