namespace Template.Domain.Common.Interfaces;

/// <summary>
/// 
/// </summary>
public interface IEntity
{

}


/// <summary>
/// 
/// </summary>
/// <typeparam name="TId"></typeparam>
public interface IEntity<TId> : IEntity
{
    TId Id { get; set; }
}
