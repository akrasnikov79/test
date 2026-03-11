using System.Security.Cryptography;
using System.Text;
using Template.Application.Common.Hashing;

namespace Template.Infrastructure.Common.Services;

/// <summary>
/// Сервис для вычисления хешей
/// </summary>
public class HashingService : IHashingService
{
    /// <summary>
    /// Вычисляет SHA256 хеш для входной строки и возвращает его в виде Base64 строки
    /// </summary>
    /// <param name="input">Входная строка для хеширования</param>
    /// <returns>Base64 представление SHA256 хеша</returns>
    /// <exception cref="ArgumentNullException">Выбрасывается, если input равен null</exception>
    public string ComputeHash(string input)
    {
        ArgumentNullException.ThrowIfNull(input);
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(input));
        return Convert.ToBase64String(bytes);
    }
} 
