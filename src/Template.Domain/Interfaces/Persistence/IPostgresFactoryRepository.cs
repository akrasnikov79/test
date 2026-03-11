using Ardalis.Specification;
using Template.Domain.Common.Interfaces;
using Template.Domain.Common.Persistence;

namespace Template.Domain.Interfaces.Persistence;

public interface IPostgresFactoryRepository<T> : IReadRepositoryBase<T>, IRepositoryBase<T>, IRepositoryFactory<T> where T : class, IAggregateRoot
{
}
