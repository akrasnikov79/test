using System.ComponentModel.DataAnnotations;

namespace Template.Domain.Dto;

public class UserDto
{
    public int Id { get; set; }
    
    [Required]
    [StringLength(100)]
    public string Login { get; set; } = string.Empty;
    
    [Required]
    [StringLength(200)]
    public string Name { get; set; } = string.Empty;
    
    public DateTimeOffset? LastLogin { get; set; }
    
    public List<int> RoleIds { get; set; } = new List<int>();
    
    public List<int> OrganizationIds { get; set; } = new List<int>();
    
    public DateTimeOffset CreateAt { get; set; }
    
    public DateTimeOffset? UpdateAt { get; set; }
}

public class CreateUserRequest
{
    [Required]
    [StringLength(100)]
    public string Login { get; set; } = string.Empty;
    
    [Required]
    [StringLength(200)]
    public string Name { get; set; } = string.Empty;
    
    public List<int> RoleIds { get; set; } = new List<int>();
    
    public List<int> OrganizationIds { get; set; } = new List<int>();
}

public class UpdateUserRequest
{
    [Required]
    [StringLength(100)]
    public string Login { get; set; } = string.Empty;
    
    [Required]
    [StringLength(200)]
    public string Name { get; set; } = string.Empty;
    
    public List<int> RoleIds { get; set; } = new List<int>();
    
    public List<int> OrganizationIds { get; set; } = new List<int>();
}
