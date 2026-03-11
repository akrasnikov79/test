namespace Template.Domain.Common.Interfaces;

public interface ICreateAuditable
{
    /// <summary>
    /// CreatedAt и CreateAt — более лаконично и часто используемо и подразумевает дату и время.
    /// </summary>
    DateTimeOffset CreatedDate { get; set; } 
}
