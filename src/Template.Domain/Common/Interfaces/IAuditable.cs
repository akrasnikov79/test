namespace Template.Domain.Common.Interfaces;
 
public interface IAuditable
{ 
    DateTimeOffset CreateAt { get; set; } 
    DateTimeOffset? UpdateAt { get; set; }
}
