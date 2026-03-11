using Template.Domain.Common.Interfaces;

namespace Template.Domain.Entities;


public class Organization : IEntity<int>, IAggregateRoot, IAuditable
{
    public int Id { get; set; } 
    public string? Name { get; set; } 

    
    public virtual List<User>? Users { get; set; } = [];
    public virtual List<Role>? Roles { get; set; } = [];
   
    
    public DateTimeOffset CreateAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? UpdateAt { get; set; } = DateTimeOffset.UtcNow;
    
}
