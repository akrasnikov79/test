using Mapster;
using Ardalis.Specification;
using Ardalis.Specification.EntityFrameworkCore;

using Template.Domain.Common.Interfaces;
using Template.Domain.Interfaces.Persistence;
using Template.Infrastructure.Persistence.Context;

namespace Template.Infrastructure.Persistence.Repositories;

public class PostgresRepository<T> : RepositoryBase<T>, IPostgresRepository<T> /*IReadRepository<T>, IRepository<T>*/
    where T : class, IAggregateRoot
{
    public PostgresRepository(PostgresDbContext context)
        : base(context)
    {
    }

    // We override the default behavior when mapping to a dto.
    // We're using Mapster's ProjectToType here to immediately map the result from the database.
    // This is only done when no Selector is defined, so regular specifications with a selector also still work.
    protected override IQueryable<TResult> ApplySpecification<TResult>(ISpecification<T, TResult> specification) =>
        specification.Selector is not null
            ? base.ApplySpecification(specification)
            : ApplySpecification(specification, false)
                .ProjectToType<TResult>();
}
