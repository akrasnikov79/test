using Ardalis.Specification;
using Template.Domain.Entities;

namespace Template.Domain.Specifications;

/// <summary>
/// Спецификация для поиска пользователя по логину с организациями
/// </summary>
public class GetUserMobileByLoginSpec : SingleResultSpecification<User>
{
    /// <summary>
    /// Инициализация спецификации для поиска пользователя по логину с полной загрузкой связанных данных
    /// </summary>
    /// <param name="login">Логин пользователя</param>
    public GetUserMobileByLoginSpec(string login)
    {
        Query.Where(x => x.Login == login);
              
    }

    /// <summary>
    /// Инициализация спецификации для поиска пользователя по логину с контролем загрузки связанных данных
    /// </summary>
    /// <param name="login">Логин пользователя</param> 
    /// <param name="include">Включать ли загрузку</param>
    public GetUserMobileByLoginSpec(string login, bool include = true)
    {
        Query.Where(x => x.Login == login)
             .AsNoTracking(); // Отключаем отслеживание изменений для повышения производительности

        if (include)
        {
            Query.AsSplitQuery(); // Разделяем запрос только если есть Include
            Query.Include(x => x.Organizations);           
        } 
    }
}
