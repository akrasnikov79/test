namespace Template.Domain.Common.Persistence;

public interface IRepositoryFactory<T> where T : class
{
    Task<T> AddAsync(T entity, bool isCollection, CancellationToken cancellationToken = default);
    Task<int> UpdateAsync(T entity, bool isCollection, CancellationToken cancellationToken = default); 
}
