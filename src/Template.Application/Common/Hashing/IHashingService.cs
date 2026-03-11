using Template.Domain.Common.Interfaces;

namespace Template.Application.Common.Hashing;

/// <summary>
/// Интерфейс сервиса для вычисления хешей
/// </summary>
public interface IHashingService : ITransientService
{
    /// <summary>
    /// Вычисляет SHA256 хеш для входной строки и возвращает его в виде Base64 строки
    /// </summary>
    /// <param name="input">Входная строка для хеширования</param>
    /// <returns>Base64 представление SHA256 хеша</returns>
    /// <exception cref="ArgumentNullException">Выбрасывается, если input равен null</exception>
    string ComputeHash(string input);
} 
