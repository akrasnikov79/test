namespace Template.Domain.Common.Exceptions;

/// <summary>
/// Исключение для завершения обработки при существующем пользователе
/// </summary>
public class UserProcessingException : Exception
{
    public UserProcessingException(string message) : base(message) { }
} 
