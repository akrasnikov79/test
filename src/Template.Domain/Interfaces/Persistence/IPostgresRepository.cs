using Ardalis.Specification;
using Template.Domain.Common.Interfaces;

namespace Template.Domain.Interfaces.Persistence;

public interface IPostgresRepository<T> : IReadRepositoryBase<T>, IRepositoryBase<T> where T : class,  IAggregateRoot
{
}
