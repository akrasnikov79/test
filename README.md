# Template Project

Шаблон ASP.NET Core приложения с чистой архитектурой (Onion Architecture) для быстрого старта enterprise-проектов.

## 🏗️ Архитектура

Проект построен на основе принципов **Clean Architecture (Onion Architecture)** и разделен на следующие слои:

```
┌─────────────────────────────────────┐
│         Template.Web (API)          │
│       Template.Worker (Jobs)        │
├─────────────────────────────────────┤
│    Template.Infrastructure          │
├─────────────────────────────────────┤
│      Template.Application           │
├─────────────────────────────────────┤
│        Template.Domain              │
└─────────────────────────────────────┘
```

### Слои проекта

- **Template.Domain** - доменный слой с сущностями, интерфейсами и спецификациями
- **Template.Application** - бизнес-логика приложения, CQRS паттерны, валидация
- **Template.Infrastructure** - реализация инфраструктурных сервисов (БД, кэширование, логирование, и т.д.)
- **Template.Web** - Web API приложение
- **Template.Worker** - фоновые задачи и воркеры

## ⚡ Основные технологии

- **.NET 8.0**
- **Entity Framework Core** - ORM для работы с PostgreSQL
- **PostgreSQL** - основная база данных
- **MongoDB** - NoSQL база данных
- **Hangfire** - фоновые задачи
- **Redis** - кэширование и очереди
- **Serilog** - структурированное логирование
- **OpenTelemetry** - распределенная трассировка и метрики
- **Elasticsearch** - хранилище логов
- **FusionCache** - многоуровневое кэширование
- **FluentValidation** - валидация моделей
- **AutoMapper / Mapster** - маппинг объектов
- **Ardalis.Specification** - паттерн спецификации для запросов
- **Swagger/OpenAPI** - документация API

## 🚀 Возможности

### ✅ Уже реализовано

- ✅ **DbContextFactory** - фабрика контекстов БД(фоновые задачи)
- ✅ **Background Jobs (Hangfire)** - система фоновых задач
- ✅ **OpenTelemetry** - наблюдаемость и трассировка
- ✅ **Repository Pattern** - с поддержкой спецификаций (Ardalis.Specification)
- ✅ **Caching (FusionCache + Redis)** - многоуровневое кэширование
- ✅ **Logging (Serilog)** - структурированное логирование
- ✅ **Exception Handling** - глобальная обработка ошибок
- ✅ **Request/Response Logging** - middleware для логирования запросов
- ✅ **Validation** - FluentValidation с behaviors
- ✅ **Swagger/OpenAPI** - документация API
- ✅ **Onion Architecture** - разделение на слои
- ✅ **Common Interfaces** - IBackgroundService и другие
- ✅ **AuditTrail** - базовый аудит изменений сущностей в БД

### 🔄 Roadmap (в разработке)

#### Высокий приоритет

- [ ] **Logging Configuration** - настройка Serilog с stdout и Elasticsearch
- [ ] **ELK Stack** - полная настройка Elasticsearch, Kibana
- [ ] **Feature Flags** - система переключателей функциональности
- [ ] **File Service** - единый интерфейс IFileService (LocalFileStorage, MinIO)
- [ ] **Serializer Service** - унифицированный ISerializerService (Newtonsoft.Json, System.Text.Json)
- [ ] **Connection String Security** - скрытие чувствительных данных в логах (PostgreSQL)

#### Средний приоритет

- [ ] **AuditTrail Enhancement** - расширение функциональности аудита (добавление UserId, API для просмотра истории, фильтрация)
- [ ] **RabbitMQ Configuration** - настройка библиотеки для работы с очередями
- [ ] **Integration Events** - события для RabbitMQ (MassTransit)
- [ ] **Database Migration Project** - отдельный проект для миграций
- [ ] **Localization** - мультиязычность приложения
- [ ] **CORS Configuration** - настройка политик CORS
- [ ] **Configuration Logging** - логирование конфигурации приложения при старте
- [ ] **Options Extensions** - расширения для работы с settings

#### Низкий приоритет

- [ ] **Rate Limiter** - ограничение частоты запросов
- [ ] **Libraries Integration** - интеграция дополнительных библиотек 

## 📦 Установка и запуск

### Предварительные требования

- .NET 8.0 SDK
- PostgreSQL 14+
- MongoDB 6+
- Redis 7+
- Docker и Docker Compose (опционально)

### Запуск через Docker Compose

```bash
cd deploy
docker-compose up -d
```

### Локальный запуск

1. Клонируйте репозиторий
2. Обновите строки подключения в `appsettings.Development.json`
3. Примените миграции БД:

```bash
cd src/Template.Web
dotnet ef database update
```

4. Запустите приложение:

```bash
# Web API
dotnet run --project src/Template.Web/Template.Web.csproj

# Worker
dotnet run --project src/Template.Worker/Template.Worker.csproj
```

### Конфигурация

Основные настройки находятся в:
- `src/Template.Web/appsettings.json` - настройки Web API
- `src/Template.Web/Configurations/` - JSON конфигурации для различных модулей
- `src/Template.Worker/appsettings.json` - настройки Worker

## 📚 Структура проекта

```
src/
├── Template.Domain/              # Доменный слой
│   ├── Entities/                 # Сущности домена
│   ├── Interfaces/               # Интерфейсы домена
│   ├── Specifications/           # Спецификации для запросов
│   └── Dto/                      # DTO объекты
│
├── Template.Application/         # Слой приложения
│   ├── Features/                 # Функциональность по фичам
│   ├── Common/                   # Общие компоненты
│   │   └── Hashing/             # Хэширование
│   └── Startup.cs               # Регистрация сервисов
│
├── Template.Infrastructure/      # Инфраструктурный слой
│   ├── Persistence/             # Работа с БД
│   ├── Caching/                 # Кэширование
│   ├── BackgroundJobs/          # Фоновые задачи
│   ├── Logging/                 # Логирование
│   ├── Middleware/              # Middleware компоненты
│   ├── Observability/           # OpenTelemetry
│   ├── Serializer/              # Сериализация
│   └── Events/                  # События
│
├── Template.Web/                # Web API проект
│   ├── Controllers/             # API контроллеры
│   ├── Configurations/          # Конфигурационные файлы
│   └── Program.cs              # Точка входа
│
├── Template.Worker/             # Worker проект
│   ├── Controllers/             # Контроллеры задач
│   └── Program.cs              # Точка входа
│
└── Template.Tests.Unit/         # Юнит-тесты
```

## 🔧 Конфигурация модулей

Проект использует модульную систему конфигурации через отдельные JSON файлы:

- `database.json` - настройки подключения к БД
- `cache.json` - настройки Redis и FusionCache
- `hangfire.json` - настройки фоновых задач
- `logger.json` - настройки Serilog
- `opentelemetry.json` - настройки трассировки
- И другие...

## 🏛️ Паттерны и практики

### Repository Pattern + Specification

Использование спецификаций для построения сложных запросов:

```csharp
// Определение спецификации
public class UserByEmailSpec : Specification<User, UserDto>
{
    public UserByEmailSpec(string email)
    {
        Query.Where(u => u.Email == email);
        
        // AsSplitQuery() разбивает один большой запрос на несколько маленьких
        // Вместо: SELECT * FROM Users LEFT JOIN Roles LEFT JOIN Organizations (декартово произведение)
        // Генерирует: 
        //   1) SELECT * FROM Users WHERE Email = @email
        //   2) SELECT * FROM Roles WHERE UserId IN (...) AND IsActive = true
        Query.AsSplitQuery(); 
        Query.Include(u => u.Roles.Where(r => r.IsActive)); 
        Query.AsNoTracking(); // Отключаем отслеживание для производительности
    } 
} 

// Использование в сервисе или handler
public class GetUserByEmailQueryHandler : IRequestHandler<GetUserByEmailQuery, UserDto?>
{
    private readonly IPostgresRepository<User> _userRepository;

    public GetUserByEmailQueryHandler(IPostgresRepository<User> userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<UserDto?> Handle(GetUserByEmailQuery request, CancellationToken cancellationToken)
    {
        // Использование спецификации с загрузкой связанных данных
        var spec = new UserByEmailSpec(request.Email);
        var user = await _userRepository.FirstOrDefaultAsync(spec, cancellationToken);
        
        return user != null ? MapToDto(user) : null;
    }
}
``` 

### CQRS с MediatR

Разделение команд и запросов через MediatR (готово к использованию).

### Background Jobs

Фоновые задачи через Hangfire с поддержкой:
- Повторяющихся задач (Recurring Jobs)
- Отложенных задач (Delayed Jobs)
- Очередей (Queue Processing)

### Middleware Pipeline

- Exception handling
- Request/Response logging
- Validation
- OpenTelemetry tracing

## 📊 Наблюдаемость

### Логирование

- Структурированные логи через Serilog
- Вывод в консоль и Elasticsearch
- Enrichers: Environment, Thread, Process, Caller

### Трассировка

- OpenTelemetry OTLP export
- Автоматическая инструментация для:
  - ASP.NET Core
  - Entity Framework Core
  - HTTP клиентов

### Метрики

- Экспорт метрик через OpenTelemetry
- Интеграция с FusionCache

## 🧪 Тестирование

```bash
cd src/Template.Tests.Unit
dotnet test
```

## 📄 API Документация

После запуска приложения документация Swagger доступна по адресу:
- Development: `https://localhost:5001/swagger`
- Production: `https://your-domain/swagger`

## 🤝 Вклад в проект

1. Форкните репозиторий
2. Создайте feature branch (`git checkout -b feature/AmazingFeature`)
3. Закоммитьте изменения (`git commit -m 'Add some AmazingFeature'`)
4. Запушьте в branch (`git push origin feature/AmazingFeature`)
5. Откройте Pull Request

## 📝 Лицензия

Этот проект является внутренним шаблоном для корпоративной разработки.

## 📞 Контакты

Для вопросов и предложений создавайте Issues в репозитории.

---

**Важно:** Перед использованием в production необходимо:
1. Изменить все стандартные пароли и секреты(желательно использовать переменные окружения или hashicorp Vault)
2. Настроить правильные connection strings
3. Включить HTTPS
4. Настроить CORS политики
5. Провести security audit
6. Настроить мониторинг и алертинг

