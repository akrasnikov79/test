using Ardalis.Specification;
using Ardalis.Specification.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Template.Domain.Common.Interfaces;
using Template.Domain.Common.Persistence;

namespace Template.Infrastructure.Persistence.Repositories.Common;

/// <summary>
/// Generic repository implementation using IDbContextFactory for better performance and resource management.
/// This implementation creates a new DatabaseContext instance per operation, which is ideal for scalable applications.
/// </summary>
/// <typeparam name="T">Entity type that implements IAggregateRoot</typeparam>
/// <typeparam name="TContext">DatabaseContext type</typeparam>

public abstract class RepositoryFactoryBase<T, TContext> : IRepository<T>, IReadRepository<T>, Domain.Common.Persistence.IRepositoryFactory<T>
    where T : class, IAggregateRoot
    where TContext : DbContext
{
    private readonly IDbContextFactory<TContext> _factory;

    protected RepositoryFactoryBase(IDbContextFactory<TContext> factory)
    {
        _factory = factory ?? throw new ArgumentNullException(nameof(factory));
    }

    public virtual async Task<T> AddAsync(T entity, CancellationToken cancellationToken = default)
    {
        using var context = await _factory.CreateDbContextAsync(cancellationToken);
        context.Set<T>().Add(entity);
        await SaveChangesAsync(context, cancellationToken);
        return entity;
    }

    public virtual async Task<T> AddAsync(T entity, bool isCollection, CancellationToken cancellationToken = default)
    {
        await using var context = await _factory.CreateDbContextAsync(cancellationToken);

        if (isCollection)
        {
            foreach (var entry in context.Entry(entity).Navigations)
            {
                if (entry is CollectionEntry collectionEntry)
                {
                    foreach (var relatedEntity in collectionEntry.CurrentValue as IEnumerable<object> ?? Enumerable.Empty<object>())
                    {
                        var relatedEntry = context.Entry(relatedEntity);
                        if (relatedEntry.Property("Id").CurrentValue is int id && id > 0)
                        {
                            context.Attach(relatedEntity);
                        }
                    }
                }
            }
        }

        context.Set<T>().Add(entity);
        await SaveChangesAsync(context, cancellationToken);
        return entity;
    }

    public virtual async Task<int> UpdateAsync(T entity, CancellationToken cancellationToken = default)
    {
        using var context = await _factory.CreateDbContextAsync(cancellationToken);
        context.Set<T>().Update(entity);
        return await SaveChangesAsync(context, cancellationToken);
    }

    public virtual async Task<int> UpdateAsync(T entity, bool isCollection, CancellationToken cancellationToken = default)
    {
        using var context = await _factory.CreateDbContextAsync(cancellationToken);

        if (isCollection)
        {
            foreach (var entry in context.Entry(entity).Navigations)
            {
                if (entry is CollectionEntry collectionEntry)
                {
                    foreach (var relatedEntity in collectionEntry.CurrentValue as IEnumerable<object> ?? Enumerable.Empty<object>())
                    {
                        var relatedEntry = context.Entry(relatedEntity);
                        if (relatedEntry.Property("Id").CurrentValue is int id && id > 0)
                        {
                            context.Attach(relatedEntity);
                        }
                    }
                }
            }
        }
        context.Set<T>().Update(entity);
        return await SaveChangesAsync(context, cancellationToken);
    }

    public virtual async Task<IEnumerable<T>> AddRangeAsync(IEnumerable<T> entities, CancellationToken cancellationToken = default)
    {
        using var context = await _factory.CreateDbContextAsync(cancellationToken);
        context.Set<T>().AddRange(entities);
        await SaveChangesAsync(context, cancellationToken);
        return entities;
    }
     
    public virtual async Task<int> UpdateRangeAsync(IEnumerable<T> entities, CancellationToken cancellationToken = default)
    {
        using var context = await _factory.CreateDbContextAsync(cancellationToken);
        context.Set<T>().UpdateRange(entities);
        return await SaveChangesAsync(context, cancellationToken);
    }

    public virtual async Task<int> DeleteAsync(T entity, CancellationToken cancellationToken = default)
    {
        using var context = await _factory.CreateDbContextAsync(cancellationToken);
        context.Set<T>().Remove(entity);
        return await SaveChangesAsync(context, cancellationToken);
    }

    public virtual async Task<int> DeleteRangeAsync(IEnumerable<T> entities, CancellationToken cancellationToken = default)
    {
        using var context = await _factory.CreateDbContextAsync(cancellationToken);
        context.Set<T>().RemoveRange(entities);
        return await SaveChangesAsync(context, cancellationToken);
    }

    public virtual async Task<int> DeleteRangeAsync(ISpecification<T> specification, CancellationToken cancellationToken = default)
    {
        using var context = await _factory.CreateDbContextAsync(cancellationToken);
        var entities = await ListAsync(specification, context, cancellationToken);
        context.Set<T>().RemoveRange(entities);
        return await SaveChangesAsync(context, cancellationToken);
    }

    public virtual async Task<T?> GetByIdAsync<TId>(TId id, CancellationToken cancellationToken = default) where TId : notnull
    {
        using var context = await _factory.CreateDbContextAsync(cancellationToken);
        return await context.Set<T>().FindAsync(new object[] { id }, cancellationToken);
    }

    public virtual async Task<T?> GetBySpecAsync(ISpecification<T> specification, CancellationToken cancellationToken = default)
    {
        using var context = await _factory.CreateDbContextAsync(cancellationToken);
        return await ApplySpecification(specification, context).FirstOrDefaultAsync(cancellationToken);
    }

    public virtual async Task<TResult?> GetBySpecAsync<TResult>(ISpecification<T, TResult> specification, CancellationToken cancellationToken = default)
    {
        using var context = await _factory.CreateDbContextAsync(cancellationToken);
        return await ApplySpecification(specification, context).FirstOrDefaultAsync(cancellationToken);
    }

    public virtual async Task<T?> FirstOrDefaultAsync(ISpecification<T> specification, CancellationToken cancellationToken = default)
    {
        using var context = await _factory.CreateDbContextAsync(cancellationToken);
        return await ApplySpecification(specification, context).FirstOrDefaultAsync(cancellationToken);
    }

    public virtual async Task<TResult?> FirstOrDefaultAsync<TResult>(ISpecification<T, TResult> specification, CancellationToken cancellationToken = default)
    {
        using var context = await _factory.CreateDbContextAsync(cancellationToken);
        return await ApplySpecification(specification, context).FirstOrDefaultAsync(cancellationToken);
    }

    public virtual async Task<T?> SingleOrDefaultAsync(ISingleResultSpecification<T> specification, CancellationToken cancellationToken = default)
    {
        using var context = await _factory.CreateDbContextAsync(cancellationToken);
        return await ApplySpecification(specification, context).SingleOrDefaultAsync(cancellationToken);
    }

    public virtual async Task<TResult?> SingleOrDefaultAsync<TResult>(ISingleResultSpecification<T, TResult> specification, CancellationToken cancellationToken = default)
    {
        using var context = await _factory.CreateDbContextAsync(cancellationToken);
        return await ApplySpecification(specification, context).SingleOrDefaultAsync(cancellationToken);
    }

    public virtual async Task<List<T>> ListAsync(CancellationToken cancellationToken = default)
    {
        using var context = await _factory.CreateDbContextAsync(cancellationToken);
        return await context.Set<T>().ToListAsync(cancellationToken);
    }

    public virtual async Task<List<T>> ListAsync(ISpecification<T> specification, CancellationToken cancellationToken = default)
    {
        using var context = await _factory.CreateDbContextAsync(cancellationToken);
        return await ListAsync(specification, context, cancellationToken);
    }

    public virtual async Task<List<TResult>> ListAsync<TResult>(ISpecification<T, TResult> specification, CancellationToken cancellationToken = default)
    {
        using var context = await _factory.CreateDbContextAsync(cancellationToken);
        return await ApplySpecification(specification, context).ToListAsync(cancellationToken);
    }

    public virtual async Task<int> CountAsync(ISpecification<T> specification, CancellationToken cancellationToken = default)
    {
        using var context = await _factory.CreateDbContextAsync(cancellationToken);
        return await ApplySpecification(specification, context).CountAsync(cancellationToken);
    }

    public virtual async Task<int> CountAsync(CancellationToken cancellationToken = default)
    {
        using var context = await _factory.CreateDbContextAsync(cancellationToken);
        return await context.Set<T>().CountAsync(cancellationToken);
    }

    public virtual async Task<bool> AnyAsync(ISpecification<T> specification, CancellationToken cancellationToken = default)
    {
        using var context = await _factory.CreateDbContextAsync(cancellationToken);
        return await ApplySpecification(specification, context).AnyAsync(cancellationToken);
    }

    public virtual async Task<bool> AnyAsync(CancellationToken cancellationToken = default)
    {
        using var context = await _factory.CreateDbContextAsync(cancellationToken);
        return await context.Set<T>().AnyAsync(cancellationToken);
    }

    public virtual IAsyncEnumerable<T> AsAsyncEnumerable(ISpecification<T> specification)
    {
        throw new NotSupportedException("AsAsyncEnumerable is not supported with DatabaseContextFactory pattern. Use ListAsync instead.");
    }

    public virtual async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        using var context = await _factory.CreateDbContextAsync(cancellationToken);
        return await SaveChangesAsync(context, cancellationToken);
    }

    // Protected methods for derived classes
    protected virtual async Task<List<T>> ListAsync(ISpecification<T> specification, TContext context, CancellationToken cancellationToken = default)
    {
        return await ApplySpecification(specification, context).ToListAsync(cancellationToken);
    }

    protected virtual IQueryable<T> ApplySpecification(ISpecification<T> specification, TContext context, bool evaluateCriteriaOnly = false)
    {
        return SpecificationEvaluator.Default.GetQuery(context.Set<T>().AsQueryable(), specification, evaluateCriteriaOnly);
    }

    protected virtual IQueryable<TResult> ApplySpecification<TResult>(ISpecification<T, TResult> specification, TContext context)
    {
        if (specification.Selector is null)
        {
            throw new SelectorNotFoundException();
        }

        return SpecificationEvaluator.Default.GetQuery(context.Set<T>().AsQueryable(), specification);
    }

    protected virtual async Task<int> SaveChangesAsync(TContext context, CancellationToken cancellationToken = default)
    {
        return await context.SaveChangesAsync(cancellationToken);
    }
}
