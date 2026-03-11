using Mapster;
using Ardalis.Specification;
using Microsoft.EntityFrameworkCore;
using Template.Domain.Common.Interfaces;
using Template.Domain.Common.Persistence;
using Template.Infrastructure.Persistence.Context;
using Template.Infrastructure.Persistence.Repositories.Common;

namespace Template.Infrastructure.Persistence.Repositories;

public class PostgresFactoryRepository<T> : RepositoryFactoryBase<T, PostgresDbContext>,
                                                            IRepository<T>,
                                                            IReadRepository<T>,
                                                            IRepositoryFactory<T> where T : class, IAggregateRoot
{
    public PostgresFactoryRepository(IDbContextFactory<PostgresDbContext> factory) : base(factory)
    {
    }

    // We override the default behavior when mapping to a dto.
    // We're using Mapster's ProjectToType here to immediately map the result from the database.
    // This is only done when no Selector is defined, so regular specifications with a selector also still work.
    protected override IQueryable<TResult> ApplySpecification<TResult>(ISpecification<T, TResult> specification, PostgresDbContext context) =>
        specification.Selector is not null
            ? base.ApplySpecification(specification, context)
            : ApplySpecification(specification, context, false)
                .ProjectToType<TResult>();
}
