using Ardalis.Specification;
using Template.Domain.Entities;

namespace Template.Domain.Specifications;

/// <summary>
/// Спецификация для поиска организации PostgreSQL по ID
/// </summary>
public class OrganizationByIdSpec : SingleResultSpecification<Organization>
{
    /// <summary>
    /// Конструктор спецификации для поиска организации по ID
    /// </summary>
    /// <param name="id">ID организации</param>
    public OrganizationByIdSpec(int id)
    {
        Query.AsNoTracking().Where(x => x.Id == id);
    }
}
