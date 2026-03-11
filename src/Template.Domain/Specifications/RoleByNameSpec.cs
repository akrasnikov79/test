using Ardalis.Specification;
using Template.Domain.Entities;

namespace Template.Domain.Specifications;

/// <summary>
/// Спецификация для поиска роли по имени
/// </summary>
public class RoleByNameSpec : SingleResultSpecification<Role>
{
    /// <summary>
    /// Конструктор спецификации
    /// </summary>
    /// <param name="name">Название роли</param>
    public RoleByNameSpec(string name)
    {
        Query.AsNoTracking().Where(x => x.Name == name);
    }
} 
