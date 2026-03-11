using Template.Domain.Common.Interfaces;

namespace Template.Domain.Entities;


 
public class User : IEntity<int>, IAggregateRoot, IAuditable, ICacheable
{

    public int Id { get; set; } 
    public required string Login { get; set; }

    public required string Name { get; set; } = string.Empty; 

    public DateTimeOffset? LastLogin { get; set; } 

    public virtual List<Role> Roles  { get; set; } = [];

    public virtual List<Organization> Organizations { get; set; } = new List<Organization>(); 

    public DateTimeOffset CreateAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? UpdateAt { get; set; } = DateTimeOffset.UtcNow;

    public string GetEntityName()
    {
        return GetType().Name;
    }
}
