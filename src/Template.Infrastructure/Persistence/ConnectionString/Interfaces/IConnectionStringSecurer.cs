using Template.Domain.Common.Interfaces;

namespace Template.Infrastructure.Persistence.ConnectionString.Interfaces;

public interface IConnectionStringSecurer : ITransientService
{
    string? MakeSecure(string? connectionString, string? dbProvider = null);
}
