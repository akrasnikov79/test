using Ardalis.Specification;
using Template.Domain.Common.Interfaces;

namespace Template.Domain.Common.Persistence;

/// <summary>
/// The read-only repository for an aggregate root.
/// </summary>
public interface IReadRepository<T> : IReadRepositoryBase<T>
    where T : class, IAggregateRoot
{
}
