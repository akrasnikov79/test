# MongoDB Configuration Databases

## Обзор

Этот проект использует структуру для хранения конфигураций в MongoDB:

### 🆕 Структура конфигурационных баз данных
- **Базы данных**: 
  - `Development_Configurations`
  - `Stage_Configurations`
  - `Prod_Configurations`
- **Принцип**: Отдельная база данных для каждого окружения, каждая секция конфигурации - отдельная коллекция

## 📋 Структура новых баз данных

Каждая база данных конфигураций содержит следующие коллекции:

| Коллекция | Описание | Исходный файл |
|-----------|----------|---------------|
| `CacheSettings` | Настройки кэширования | `cache.{Environment}.json` |
| `CorsSettings` | Настройки CORS | `cors.{Environment}.json` |
| `DatabaseSettings` | Настройки подключений к БД | `database.{Environment}.json` |
| `HangfireSettings` | Настройки фоновых задач | `hangfire.{Environment}.json` |
| `LoggerSettings` | Настройки логирования | `logger.{Environment}.json` |
| `MiddlewareSettings` | Настройки middleware | `middleware.{Environment}.json` |
| `OpenApiSettings` | Настройки Swagger/OpenAPI | `openapi.{Environment}.json` |
| `SecuritySettings` | Настройки безопасности | `security.{Environment}.json` |
| `SecurityHeaderSettings` | Настройки заголовков безопасности | `securityheaders.{Environment}.json` |

## 🚀 Инициализация

### Запуск через Docker Compose
```bash
docker-compose up -d
```

### Ручной запуск скрипта
```bash
# Подключиться к MongoDB и выполнить скрипт
mongosh --file deploy/mongo-init.js
```

## 🔧 Настройка переменных окружения

### Создание .env файла (опционально)

Для удобной работы с переменными окружения создайте файл `.env` в корне проекта:

```env
# MongoDB Configuration
MONGO_CONNECTION_STRING=mongodb://localhost:27017
MONGO_DATABASE=ConfigsDb
MONGO_COLLECTION=AppSettings
```

**Примечание**: Не забудьте добавить `.env` в `.gitignore`, чтобы не коммитить чувствительные данные.

## 👥 Пользователи MongoDB

Для каждой базы данных конфигураций создаются следующие пользователи:

| Пользователь | Права доступа | Пароль |
|-------------|---------------|---------|
| `config_admin` | Чтение и запись | `ConfigAdmin123!` |
| `config_reader` | Только чтение | `ConfigReader123!` |

## 📊 Примеры запросов

### Получение настроек кэша для Development
```javascript
// Подключение к базе данных Development_Configurations
use('Development_Configurations');

// Получить настройки кэширования
db.CacheSettings.findOne({_id: "cache_config"});
```

### Получение настроек базы данных для Stage
```javascript
// Подключение к базе данных Stage_Configurations
use('Stage_Configurations');

// Получить все настройки подключений к БД
db.DatabaseSettings.find({});

// Получить настройки основной БД
db.DatabaseSettings.findOne({type: "main"});
```

### Обновление настроек безопасности для Production
```javascript
// Подключение к базе данных Prod_Configurations
use('Prod_Configurations');

// Обновить время жизни JWT токена
db.SecuritySettings.updateOne(
  {_id: "security_config"},
  {
    $set: {
      "JwtSettings.tokenExpirationInMinutes": 120,
      updatedAt: new Date()
    }
  }
);
```

## 🔍 Индексы

Для оптимизации производительности созданы следующие индексы:

- `environment` - для поиска по окружению
- `createdAt` - для сортировки по дате создания
- `updatedAt` - для сортировки по дате обновления
- `type` - для коллекции `DatabaseSettings` (тип подключения)

## 💡 Использование в C# приложении

### Конфигурация через переменные окружения

Приложение поддерживает конфигурацию подключения к MongoDB через переменные окружения:

| Переменная окружения | Описание | Значение по умолчанию |
|---------------------|----------|------------------------|
| `MONGO_CONNECTION_STRING` | Строка подключения к MongoDB | `mongodb://localhost:27017` |
| `MONGO_DATABASE` | Имя базы данных с конфигурациями | `ConfigsDb` |
| `MONGO_COLLECTION` | Имя коллекции с настройками | `AppSettings` |

#### Примеры установки переменных окружения:

**Windows (PowerShell):**
```powershell
$env:MONGO_CONNECTION_STRING="mongodb://config_reader:ConfigReader123!@localhost:27017"
$env:MONGO_DATABASE="Development_Configurations"
$env:MONGO_COLLECTION="CacheSettings"
```

**Linux/macOS:**
```bash
export MONGO_CONNECTION_STRING="mongodb://config_reader:ConfigReader123!@localhost:27017"
export MONGO_DATABASE="Development_Configurations"
export MONGO_COLLECTION="CacheSettings"
```

**Docker Compose:**
```yaml
environment:
  MONGO_CONNECTION_STRING: "mongodb://mongo:27017"
  MONGO_DATABASE: "ConfigsDb"
  MONGO_COLLECTION: "AppSettings"
```

### Пример конфигурации MongoConfigurationProvider (код)

```csharp
// В Startup.cs или Program.cs
// Автоматически читает из переменных окружения или использует значения по умолчанию
var mongoConnectionString = Environment.GetEnvironmentVariable("MONGO_CONNECTION_STRING") ?? "mongodb://localhost:27017";
var mongoDatabase = Environment.GetEnvironmentVariable("MONGO_DATABASE") ?? "ConfigsDb";
var mongoCollection = Environment.GetEnvironmentVariable("MONGO_COLLECTION") ?? "AppSettings";

builder.Configuration.AddMongoConfiguration(
    connectionString: mongoConnectionString,
    databaseName: mongoDatabase,
    collectionName: mongoCollection
);
```

### Пример использования настроек

```csharp
public class CacheService
{
    private readonly IConfiguration _configuration;
    
    public CacheService(IConfiguration configuration)
    {
        _configuration = configuration;
    }
    
    public void ConfigureCache()
    {
        var useDistributedCache = _configuration.GetValue<bool>("UseDistributedCache");
        var connectionString = _configuration.GetValue<string>("ConnectionString");
        var preferRedis = _configuration.GetValue<bool>("PreferRedis");
        
        // Использование настроек...
    }
}
```


## 🚨 Важные замечания

1. **Безопасность**: Используйте пользователя `config_reader` для чтения конфигураций в продуктивном окружении
2. **Мониторинг**: Регулярно проверяйте поля `createdAt` и `updatedAt` для отслеживания изменений
3. **Backup**: Обязательно создавайте резервные копии конфигурационных баз данных

## 📞 Поддержка

При возникновении вопросов или проблем с конфигурацией MongoDB, обратитесь к документации MongoDB или к команде разработки.
