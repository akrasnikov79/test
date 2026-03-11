// ===============================================
// СТРУКТУРА: ОТДЕЛЬНЫЕ БАЗЫ ДАННЫХ ПО ОКРУЖЕНИЯМ
// ===============================================

print("");
print("=".repeat(60));
print("Создание отдельных баз данных конфигураций по окружениям...");
print("=".repeat(60));

// ===== DEVELOPMENT CONFIGURATIONS =====
print('Создание базы данных Development_Configurations...');

// Switch to Development_Configurations database
db = db.getSiblingDB('Development_Configurations');

// Create and populate CacheSettings collection
db.CacheSettings.drop();
db.CacheSettings.insertOne({
  _id: "cache_config",
  environment: "Development",
  UseDistributedCache: true,
  PreferRedis: true,
  ConnectionString: "localhost:6379,abortConnect=False",
  createdAt: new Date(),
  updatedAt: new Date()
});

// Create and populate CorsSettings collection
db.CorsSettings.drop();
db.CorsSettings.insertOne({
  _id: "cors_config",
  environment: "Development",
  Angular: "http://localhost:4200",
  Blazor: "https://localhost:5002;https://www.mydomain.my",
  React: "http://localhost:3000",
  createdAt: new Date(),
  updatedAt: new Date()
});

// Create and populate DatabaseSettings collection
db.DatabaseSettings.drop();
db.DatabaseSettings.insertMany([
  {
    _id: "main_database_config",
    environment: "Development",
    type: "main",
    DBProvider: "postgresql",
    ConnectionString: "Host=localhost;Port=5433;Database=user_management;Username=admin;Password=admin;Include Error Detail=true;",
    createdAt: new Date(),
    updatedAt: new Date()
  },
  {
    _id: "postgres_database_config",
    environment: "Development",
    type: "postgres",
    DBProvider: "postgresql",
    ConnectionString: "Host=localhost;Port=5433;Database=admin-dump;Username=admin;Password=admin;Include Error Detail=true;",
    createdAt: new Date(),
    updatedAt: new Date()
  }
]);

// Create and populate HangfireSettings collection
db.HangfireSettings.drop();
db.HangfireSettings.insertOne({
  _id: "hangfire_config",
  environment: "Development",
  Route: "/jobs",
  Dashboard: {
    AppPath: "/",
    StatsPollingInterval: 2000,
    DashboardTitle: "Jobs"
  },
  Server: {
    HeartbeatInterval: "00:00:30",
    Queues: ["default", "notdefault", "daily"],
    SchedulePollingInterval: "00:00:15",
    ServerCheckInterval: "00:05:00",
    ServerName: null,
    ServerTimeout: "00:05:00",
    ShutdownTimeout: "00:00:15",
    WorkerCount: 1
  },
  Configurations: {
    PostgresSync: {
      Schedule: "*/5 * * * *",
      Description: "Postgres data synchronization job runs every 5 minutes",
      TimeoutMinutes: 30,
      RetryAttempts: 2,
      Enabled: true
    }
  },
  Credentials: {
    User: "Admin",
    Password: "S3(r3tP@55w0rd"
  },
  createdAt: new Date(),
  updatedAt: new Date()
});

// Create and populate LoggerSettings collection
db.LoggerSettings.drop();
db.LoggerSettings.insertOne({
  _id: "logger_config",
  environment: "Development",
  JaegerUrl: "http://localhost:4317",
  AppName: "User profile",
  ElasticSearchUrl: "http://localhost:9200",
  ElasticUsername: "elastic",
  ElasticPassword: "YourPassword",
  WriteToFile: true,
  StructuredConsoleLogging: false,
  createdAt: new Date(),
  updatedAt: new Date()
});

// Create and populate MiddlewareSettings collection
db.MiddlewareSettings.drop();
db.MiddlewareSettings.insertOne({
  _id: "middleware_config",
  environment: "Development",
  EnableHttpsLogging: false,
  createdAt: new Date(),
  updatedAt: new Date()
});

// Create and populate OpenApiSettings collection
db.OpenApiSettings.drop();
db.OpenApiSettings.insertOne({
  _id: "openapi_config",
  environment: "Development",
  Enable: true,
  Title: "User profile service",
  Version: "1.0.0",
  Description: "service for profile",
  ContactName: "",
  ContactEmail: "admin@gmail.com",
  ContactUrl: "https://www.linkedin.com/in/akrasnikov/",
  License: true,
  LicenseName: "",
  LicenseUrl: "",
  createdAt: new Date(),
  updatedAt: new Date()
});

// Create and populate SecuritySettings collection
db.SecuritySettings.drop();
db.SecuritySettings.insertOne({
  _id: "security_config",
  environment: "Development",
  Provider: "Jwt",
  RequireConfirmedAccount: true,
  JwtSettings: {
    key: "S0M3RAN0MS3CR3T!1!MAG1C!1!",
    tokenExpirationInMinutes: 60,
    refreshTokenExpirationInDays: 7
  },
  Swagger: {
    AuthorizationUrl: "https://login.microsoftonline.com/organizations/oauth2/v2.0/authorize",
    TokenUrl: "https://login.microsoftonline.com/organizations/oauth2/v2.0/token",
    ApiScope: "api://<Your ClientId of the AzureAd Server App Registration>/access_as_user",
    OpenIdClientId: "<Your ClientId of the AzureAd Client App Registration>"
  },
  createdAt: new Date(),
  updatedAt: new Date()
});

// Create and populate SecurityHeaderSettings collection
db.SecurityHeaderSettings.drop();
db.SecurityHeaderSettings.insertOne({
  _id: "securityheader_config",
  environment: "Development",
  Enable: true,
  Headers: {
    XFrameOptions: "SAMEORIGIN",
    XContentTypeOptions: "nosniff",
    ReferrerPolicy: "same-origin",
    PermissionsPolicy: "geolocation=(), camera=()",
    SameSite: "",
    "XXSS-Protection": "1; mode=block"
  },
  createdAt: new Date(),
  updatedAt: new Date()
});

print('База данных Development_Configurations создана успешно!');

// ===== STAGE CONFIGURATIONS =====
print('Создание базы данных Stage_Configurations...');

// Switch to Stage_Configurations database
db = db.getSiblingDB('Stage_Configurations');

// Create and populate CacheSettings collection
db.CacheSettings.drop();
db.CacheSettings.insertOne({
  _id: "cache_config",
  environment: "Stage",
  UseDistributedCache: true,
  PreferRedis: true,
  ConnectionString: "redis:6379,abortConnect=False",
  createdAt: new Date(),
  updatedAt: new Date()
});

// Create and populate CorsSettings collection
db.CorsSettings.drop();
db.CorsSettings.insertOne({
  _id: "cors_config",
  environment: "Stage",
  Angular: "http://localhost:4200",
  Blazor: "https://localhost:5002;https://www.mydomain.my",
  React: "http://localhost:3000",
  Docker: "http://localhost:8000",
  RemoteHost: "",
  createdAt: new Date(),
  updatedAt: new Date()
});

// Create and populate DatabaseSettings collection
db.DatabaseSettings.drop();
db.DatabaseSettings.insertMany([
  {
    _id: "main_database_config",
    environment: "Stage",
    type: "main",
    DBProvider: "postgresql",
    ConnectionString: "Host=database;Port=5432;Database=Messaging;Username=postgres;Password=postgres;PersistSecurityInfo=True;Include Error Detail=true",
    createdAt: new Date(),
    updatedAt: new Date()
  },
  {
    _id: "postgres_database_config",
    environment: "Stage",
    type: "postgres",
    DBProvider: "postgresql",
    ConnectionString: "Host=postgres-container;Port=5433;Database=admin;Username=admin;Password=admin;PersistSecurityInfo=True;Include Error Detail=true;",
    createdAt: new Date(),
    updatedAt: new Date()
  }
]);

// Create and populate HangfireSettings collection
db.HangfireSettings.drop();
db.HangfireSettings.insertOne({
  _id: "hangfire_config",
  environment: "Stage",
  Route: "/jobs",
  Dashboard: {
    AppPath: "/",
    StatsPollingInterval: 2000,
    DashboardTitle: "Jobs"
  },
  Server: {
    HeartbeatInterval: "00:00:30",
    Queues: ["default", "notdefault", "daily"],
    SchedulePollingInterval: "00:00:15",
    ServerCheckInterval: "00:05:00",
    ServerName: null,
    ServerTimeout: "00:05:00",
    ShutdownTimeout: "00:00:15",
    WorkerCount: 1
  },
  Configurations: {
    PostgresSync: {
      Schedule: "*/5 * * * *",
      Description: "Postgres data synchronization job runs every 5 minutes",
      TimeoutMinutes: 30,
      RetryAttempts: 2,
      Enabled: true
    }
  },
  Credentials: {
    User: "Admin",
    Password: "S3(r3tP@55w0rd"
  },
  createdAt: new Date(),
  updatedAt: new Date()
});

// Create and populate LoggerSettings collection
db.LoggerSettings.drop();
db.LoggerSettings.insertOne({
  _id: "logger_config",
  environment: "Stage",
  JaegerUrl: "http://localhost:4317",
  AppName: "User profile",
  ElasticSearchUrl: "http://elastic:9200",
  ElasticUsername: "elastic",
  ElasticPassword: "Fnw7GDLjwHpzbF",
  WriteToFile: true,
  StructuredConsoleLogging: false,
  createdAt: new Date(),
  updatedAt: new Date()
});

// Create and populate MiddlewareSettings collection
db.MiddlewareSettings.drop();
db.MiddlewareSettings.insertOne({
  _id: "middleware_config",
  environment: "Stage",
  EnableHttpsLogging: true,
  createdAt: new Date(),
  updatedAt: new Date()
});

// Create and populate OpenApiSettings collection
db.OpenApiSettings.drop();
db.OpenApiSettings.insertOne({
  _id: "openapi_config",
  environment: "Stage",
  Enable: true,
  Title: "messaging-system",
  Version: "1.0.0",
  Description: "messaging-system documentation",
  ContactName: "",
  ContactEmail: "aleksey.mir79@gmail.com",
  ContactUrl: "https://www.linkedin.com/in/akrasnikov/",
  License: true,
  LicenseName: "",
  LicenseUrl: "",
  createdAt: new Date(),
  updatedAt: new Date()
});

// Create and populate SecuritySettings collection
db.SecuritySettings.drop();
db.SecuritySettings.insertOne({
  _id: "security_config",
  environment: "Stage",
  Provider: "Jwt",
  RequireConfirmedAccount: true,
  JwtSettings: {
    key: "S0M3RAN0MS3CR3T!1!MAG1C!1!",
    tokenExpirationInMinutes: 60,
    refreshTokenExpirationInDays: 7
  },
  Swagger: {
    AuthorizationUrl: "https://login.microsoftonline.com/organizations/oauth2/v2.0/authorize",
    TokenUrl: "https://login.microsoftonline.com/organizations/oauth2/v2.0/token",
    ApiScope: "api://<Your ClientId of the AzureAd Server App Registration>/access_as_user",
    OpenIdClientId: "<Your ClientId of the AzureAd Client App Registration>"
  },
  createdAt: new Date(),
  updatedAt: new Date()
});

// Create and populate SecurityHeaderSettings collection
db.SecurityHeaderSettings.drop();
db.SecurityHeaderSettings.insertOne({
  _id: "securityheader_config",
  environment: "Stage",
  Enable: true,
  Headers: {
    XFrameOptions: "SAMEORIGIN",
    XContentTypeOptions: "nosniff",
    ReferrerPolicy: "same-origin",
    PermissionsPolicy: "geolocation=(), camera=()",
    SameSite: "",
    "XXSS-Protection": "1; mode=block"
  },
  createdAt: new Date(),
  updatedAt: new Date()
});

print('База данных Stage_Configurations создана успешно!');

// ===== PRODUCTION CONFIGURATIONS =====
print('Создание базы данных Prod_Configurations...');

// Switch to Prod_Configurations database
db = db.getSiblingDB('Prod_Configurations');

// Create and populate CacheSettings collection
db.CacheSettings.drop();
db.CacheSettings.insertOne({
  _id: "cache_config",
  environment: "Production",
  UseDistributedCache: false,
  PreferRedis: false,
  ConnectionString: "localhost:6379",
  createdAt: new Date(),
  updatedAt: new Date()
});

// Create and populate CorsSettings collection
db.CorsSettings.drop();
db.CorsSettings.insertOne({
  _id: "cors_config",
  environment: "Production",
  Angular: "http://localhost:4200",
  Blazor: "https://localhost:5002;https://www.mydomain.my",
  React: "http://localhost:3000",
  createdAt: new Date(),
  updatedAt: new Date()
});

// Create and populate DatabaseSettings collection
db.DatabaseSettings.drop();
db.DatabaseSettings.insertMany([
  {
    _id: "main_database_config",
    environment: "Production",
    type: "main",
    DBProvider: "postgresql",
    ConnectionString: "Host=localhost;Port=5432;Database=admin-dump;Username=admin;Password=admin;Include Error Detail=true;",
    createdAt: new Date(),
    updatedAt: new Date()
  },
  {
    _id: "postgres_database_config",
    environment: "Production",
    type: "postgres",
    DBProvider: "postgresql",
    ConnectionString: "Host=localhost;Port=5432;Database=admin-dump;Username=admin;Password=admin;Include Error Detail=true;",
    createdAt: new Date(),
    updatedAt: new Date()
  }
]);

// Create and populate HangfireSettings collection
db.HangfireSettings.drop();
db.HangfireSettings.insertOne({
  _id: "hangfire_config",
  environment: "Production",
  Route: "/jobs",
  Dashboard: {
    AppPath: "/",
    StatsPollingInterval: 2000,
    DashboardTitle: "Jobs"
  },
  Server: {
    HeartbeatInterval: "00:00:30",
    Queues: ["default", "notdefault"],
    SchedulePollingInterval: "00:00:15",
    ServerCheckInterval: "00:05:00",
    ServerName: null,
    ServerTimeout: "00:05:00",
    ShutdownTimeout: "00:00:15",
    WorkerCount: 5
  },
  Credentials: {
    User: "Admin",
    Password: "S3(r3tP@55w0rd"
  },
  createdAt: new Date(),
  updatedAt: new Date()
});

// Create and populate LoggerSettings collection
db.LoggerSettings.drop();
db.LoggerSettings.insertOne({
  _id: "logger_config",
  environment: "Production",
  AppName: "User profile",
  ElasticSearchUrl: "http://localhost:9200",
  WriteToFile: true,
  StructuredConsoleLogging: false,
  createdAt: new Date(),
  updatedAt: new Date()
});

// Create and populate MiddlewareSettings collection
db.MiddlewareSettings.drop();
db.MiddlewareSettings.insertOne({
  _id: "middleware_config",
  environment: "Production",
  EnableHttpsLogging: false,
  createdAt: new Date(),
  updatedAt: new Date()
});

// Create and populate OpenApiSettings collection
db.OpenApiSettings.drop();
db.OpenApiSettings.insertOne({
  _id: "openapi_config",
  environment: "Production",
  Enable: true,
  Title: "messaging-system",
  Version: "1.0.0",
  Description: "messaging-system",
  ContactName: "",
  ContactEmail: "aleksey.mir79@gmail.com",
  ContactUrl: "https://www.linkedin.com/in/akrasnikov/",
  License: true,
  LicenseName: "",
  LicenseUrl: "",
  createdAt: new Date(),
  updatedAt: new Date()
});

// Create and populate SecuritySettings collection
db.SecuritySettings.drop();
db.SecuritySettings.insertOne({
  _id: "security_config",
  environment: "Production",
  Provider: "Jwt",
  RequireConfirmedAccount: true,
  JwtSettings: {
    key: "S0M3RAN0MS3CR3T!1!MAG1C!1!",
    tokenExpirationInMinutes: 60,
    refreshTokenExpirationInDays: 7
  },
  Swagger: {
    AuthorizationUrl: "https://login.microsoftonline.com/organizations/oauth2/v2.0/authorize",
    TokenUrl: "https://login.microsoftonline.com/organizations/oauth2/v2.0/token",
    ApiScope: "api://<Your ClientId of the AzureAd Server App Registration>/access_as_user",
    OpenIdClientId: "<Your ClientId of the AzureAd Client App Registration>"
  },
  createdAt: new Date(),
  updatedAt: new Date()
});

// Create and populate SecurityHeaderSettings collection
db.SecurityHeaderSettings.drop();
db.SecurityHeaderSettings.insertOne({
  _id: "securityheader_config",
  environment: "Production",
  Enable: true,
  Headers: {
    XFrameOptions: "SAMEORIGIN",
    XContentTypeOptions: "nosniff",
    ReferrerPolicy: "same-origin",
    PermissionsPolicy: "geolocation=(), camera=()",
    SameSite: "",
    "XXSS-Protection": "1; mode=block"
  },
  createdAt: new Date(),
  updatedAt: new Date()
});

print('База данных Prod_Configurations создана успешно!');

// ===== CREATE INDEXES FOR NEW DATABASES =====
print('Создание индексов для всех баз данных конфигураций...');

const configDatabases = ['Development_Configurations', 'Stage_Configurations', 'Prod_Configurations'];
const configCollections = ['CacheSettings', 'CorsSettings', 'DatabaseSettings', 'HangfireSettings', 
                          'LoggerSettings', 'MiddlewareSettings', 'OpenApiSettings', 'SecuritySettings', 'SecurityHeaderSettings'];

configDatabases.forEach(function(dbName) {
  const configDb = db.getSiblingDB(dbName);
  configCollections.forEach(function(collName) {
    // Create indexes for better performance
    configDb[collName].createIndex({ environment: 1 });
    configDb[collName].createIndex({ createdAt: -1 });
    configDb[collName].createIndex({ updatedAt: -1 });
    
    // Special index for DatabaseSettings
    if (collName === 'DatabaseSettings') {
      configDb[collName].createIndex({ type: 1 });
      configDb[collName].createIndex({ environment: 1, type: 1 });
    }
  });
  
  print(`Индексы созданы для базы данных: ${dbName}`);
});

// ===== CREATE USERS FOR NEW CONFIGURATION DATABASES =====
print('Создание пользователей для баз данных конфигураций...');

configDatabases.forEach(function(dbName) {
  const configDb = db.getSiblingDB(dbName);
  
  try {
    // Create read-write user for each configuration database
    configDb.createUser({
      user: "config_admin",
      pwd: "ConfigAdmin123!",
      roles: [
        { role: "readWrite", db: dbName },
        { role: "dbAdmin", db: dbName }
      ]
    });
    
    // Create read-only user for each configuration database
    configDb.createUser({
      user: "config_reader",
      pwd: "ConfigReader123!",
      roles: [
        { role: "read", db: dbName }
      ]
    });
    
    print(`Пользователи созданы для базы данных: ${dbName}`);
  } catch (e) {
    print(`Ошибка создания пользователей для ${dbName}: ${e.message}`);
  }
});

print("");
print("=".repeat(60));
print("РЕЗЮМЕ ИНИЦИАЛИЗАЦИИ MONGODB:");
print("=".repeat(60));
print("");
print("🗂️ СТРУКТУРА КОНФИГУРАЦИОННЫХ БАЗ ДАННЫХ:");
print("   📁 Development_Configurations");
print("   📁 Stage_Configurations");
print("   📁 Prod_Configurations");
print("");
print("📋 Каждая база данных конфигураций содержит следующие коллекции:");
print("   • CacheSettings");
print("   • CorsSettings");
print("   • DatabaseSettings");
print("   • HangfireSettings");
print("   • LoggerSettings");
print("   • MiddlewareSettings");
print("   • OpenApiSettings");
print("   • SecuritySettings");
print("   • SecurityHeaderSettings");
print("");
print("👥 Созданные пользователи для каждой базы конфигураций:");
print("   • config_admin (чтение-запись) - пароль: ConfigAdmin123!");
print("   • config_reader (только чтение) - пароль: ConfigReader123!");
print("");
print("✅ Созданы индексы для оптимизации поиска по полям:");
print("   • environment");
print("   • createdAt");
print("   • updatedAt");
print("   • type (для DatabaseSettings)");
print("");
print("=".repeat(60));
print("Инициализация MongoDB завершена успешно!");
print("=".repeat(60));