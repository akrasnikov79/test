using Ardalis.Specification;
using Template.Domain.Entities;

namespace Template.Domain.Specifications;

/// <summary>
/// Спецификация для поиска роли по ID
/// </summary>
public class RoleByIdSpec : SingleResultSpecification<Role>
{
    /// <summary>
    /// Конструктор спецификации
    /// </summary>
    /// <param name="id">ID роли</param>
    public RoleByIdSpec(int id)
    {
        Query.Where(x => x.Id == id);
    }

    /// <summary>
    /// Конструктор спецификации с возможностью отключения отслеживания
    /// </summary>
    /// <param name="id">ID роли</param>
    /// <param name="tracking">Отключить отслеживание изменений для повышения производительности</param>
    public RoleByIdSpec(int id, bool tracking) : this(id)
    {
        if (tracking == false)
        {
            Query.AsNoTracking();
        }
    }
} 
