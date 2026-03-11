using Template.Infrastructure.Options;


namespace Template.Web.Configurations;

public static class Startup
{
    public static WebApplicationBuilder AddConfigurations(this WebApplicationBuilder builder)
    {
        var env = builder.Environment;
        const string configurationsDirectory = "Configurations";
        builder.Configuration.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .AddJsonFile($"appsettings.{env.EnvironmentName}.json", optional: true, reloadOnChange: true)
                .AddJsonFile($"{configurationsDirectory}/logger.json", optional: false, reloadOnChange: true)
                .AddJsonFile($"{configurationsDirectory}/logger.{env.EnvironmentName}.json", optional: true, reloadOnChange: true)
                .AddJsonFile($"{configurationsDirectory}/cache.json", optional: false, reloadOnChange: true)
                .AddJsonFile($"{configurationsDirectory}/cache.{env.EnvironmentName}.json", optional: true, reloadOnChange: true)
                .AddJsonFile($"{configurationsDirectory}/cors.json", optional: false, reloadOnChange: true)
                .AddJsonFile($"{configurationsDirectory}/cors.{env.EnvironmentName}.json", optional: true, reloadOnChange: true)
                .AddJsonFile($"{configurationsDirectory}/database.json", optional: false, reloadOnChange: true)
                .AddJsonFile($"{configurationsDirectory}/database.{env.EnvironmentName}.json", optional: true, reloadOnChange: true)
                .AddJsonFile($"{configurationsDirectory}/middleware.json", optional: false, reloadOnChange: true)
                .AddJsonFile($"{configurationsDirectory}/middleware.{env.EnvironmentName}.json", optional: true, reloadOnChange: true)
                .AddJsonFile($"{configurationsDirectory}/hangfire.json", optional: false, reloadOnChange: true)
                .AddJsonFile($"{configurationsDirectory}/hangfire.{env.EnvironmentName}.json", optional: true, reloadOnChange: true)
                .AddJsonFile($"{configurationsDirectory}/openapi.json", optional: false, reloadOnChange: true)
                .AddJsonFile($"{configurationsDirectory}/openapi.{env.EnvironmentName}.json", optional: true, reloadOnChange: true)
                .AddJsonFile($"{configurationsDirectory}/securityheaders.json", optional: false, reloadOnChange: true)
                .AddJsonFile($"{configurationsDirectory}/securityheaders.{env.EnvironmentName}.json", optional: true, reloadOnChange: true)
                .AddJsonFile($"{configurationsDirectory}/telemetry.json", optional: false, reloadOnChange: true)
                .AddJsonFile($"{configurationsDirectory}/telemetry.{env.EnvironmentName}.json", optional: true, reloadOnChange: true)
                .AddJsonFile($"{configurationsDirectory}/security.json", optional: false, reloadOnChange: true)
                .AddJsonFile($"{configurationsDirectory}/security.{env.EnvironmentName}.json", optional: true, reloadOnChange: true);

        // Загрузка настроек MongoDB из переменных окружения
        var mongoLoadSettings = Environment.GetEnvironmentVariable("MONGO_LOAD_SETTINGS");

        if (mongoLoadSettings is not null && mongoLoadSettings.Equals("true", StringComparison.OrdinalIgnoreCase))
        {
            var mongoConnectionString = Environment.GetEnvironmentVariable("MONGO_CONNECTION_STRING")
                                    ?? throw new InvalidOperationException($"MongoDB configuration error: Environment variable MONGO_CONNECTION_STRING is set but empty");
            var mongoDatabase = Environment.GetEnvironmentVariable("MONGO_DATABASE")
                                    ?? throw new InvalidOperationException($"MongoDB configuration error: Environment variable MONGO_DATABASE is set but empty");
            var mongoCollection = Environment.GetEnvironmentVariable("MONGO_COLLECTION")
                                    ?? throw new InvalidOperationException($"MongoDB configuration error: Environment variable MONGO_COLLECTION is set but empty");

            builder.Configuration.AddMongoConfiguration(mongoConnectionString, mongoDatabase, mongoCollection);
        }


        // Добавляем переменные окружения
        // Переменные окружения имеют приоритет над всеми остальными источниками конфигурации
        // Это позволяет легко переопределять настройки в различных средах (например, в контейнерах Docker или облачных сервисах)
        // Правила именования переменных окружения:
        // - Используйте двойное подчеркивание (__) для обозначения уровней вложенности (например, MySetting__SubSetting__Key)
        // - Итоговое правило: (двоеточие) → __ (два подчёркивания)
        //   Верхний уровень → имя переменной напрямую
        //   Вложенный уровень → используйте двойное подчеркивание для разделения уровней        // 
        //   MySetting:SubSetting:Key → MySetting__SubSetting__Key
        //   Например, чтобы переопределить настройку "ConnectionStrings:DefaultConnection", используйте переменную окружения с именем "ConnectionStrings__DefaultConnection"
        // - Избегайте использования дефисов (-) в именах переменных окружения, так как они могут быть интерпретированы как минусы
        // - Избегайте использования точек (.) и двоеточий (:), так как они могут быть интерпретированы по-разному в разных операционных системах
        // - Используйте только допустимые символы для имен переменных окружения (обычно буквы, цифры и подчеркивания)
        // - Переменные окружения чувствительны к регистру в некоторых операционных системах (например, в Linux)

        builder.Configuration.AddEnvironmentVariables();

        return builder;
    }


}

