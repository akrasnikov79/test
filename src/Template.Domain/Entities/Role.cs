using Template.Domain.Common.Interfaces;

namespace Template.Domain.Entities;

 
public class Role : IEntity<int>, IAggregateRoot, IAuditable
{ 
    public int Id { get; set; } 
 
    public required string Name { get; set; }
  
    public required string Description { get; set; } 
 
    

    public virtual List<Organization> Organizations { get; set; } = [];
    public virtual List<User> Users { get; set; } = [];

    public DateTimeOffset CreateAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? UpdateAt { get; set; } = DateTimeOffset.UtcNow;
}
