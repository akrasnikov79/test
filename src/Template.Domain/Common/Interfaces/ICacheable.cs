namespace Template.Domain.Common.Interfaces;

/// <summary>
/// Базовый интерфейс для кешируемых сущностей с поддержкой тегов
/// </summary>
public interface ICacheable
{
    /// <summary>
    /// Получить теги для данной сущности (используются для группового удаления кеша)
    /// </summary>
    /// <returns>Массив тегов для кеширования</returns>
    string[] GetTags() => [GetEntityName()];

    /// <summary>
    /// Получить имя сущности для формирования тегов и ключей кеша
    /// </summary>
    /// <returns>Имя сущности</returns>
    string GetEntityName() => GetType().Name;
}
