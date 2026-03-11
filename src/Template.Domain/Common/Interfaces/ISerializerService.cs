namespace Template.Domain.Common.Interfaces;

public interface ISerializerService 
{
    string Serialize<T>(T obj);
    T Deserialize<T>(string text) where T : class;
}
