using Ardalis.Specification;
using Template.Domain.Common.Interfaces;

namespace Template.Domain.Common.Persistence;

/// <summary>
/// A special (read/write) repository for an aggregate root,
/// that also adds EntityCreated, EntityUpdated or EntityDeleted
/// events to the DomainEvents of the entities before adding,
/// updating or deleting them.
/// </summary>
public interface IRepositoryEvents<T> : IRepositoryBase<T>
    where T : class, IAggregateRoot
{
}
