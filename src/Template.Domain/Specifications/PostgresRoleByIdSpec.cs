using Ardalis.Specification;
using Template.Domain.Entities;

namespace Template.Domain.Specifications;

/// <summary>
/// Спецификация для поиска PostgreSQL роли по ID
/// </summary>
public class PostgresRoleByIdSpec : SingleResultSpecification<Role>
{
    /// <summary>
    /// Конструктор спецификации для поиска PostgreSQL роли по ID
    /// </summary>
    /// <param name="id">ID роли</param>
    public PostgresRoleByIdSpec(int id)
    {
        Query
            .Where(r => r.Id == id)
            .AsNoTracking();
    }
}
