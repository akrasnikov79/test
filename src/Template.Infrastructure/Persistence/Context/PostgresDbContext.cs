using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Template.Domain.Entities;
using Template.Domain.Interfaces.Caching;
using Template.Infrastructure.Persistence.Interceptor;

namespace Template.Infrastructure.Persistence.Context;

public class PostgresDbContext : DbContext
{
    private readonly IServiceProvider? _serviceProvider;

    public PostgresDbContext(DbContextOptions<PostgresDbContext> options, IServiceProvider? serviceProvider = null)
        : base(options)
    {
        _serviceProvider = serviceProvider;

        // Оптимизации для производительности
        //ChangeTracker.QueryTrackingBehavior = QueryTrackingBehavior.NoTracking; 
        //ChangeTracker.AutoDetectChangesEnabled = false; // Ручное управление изменениями для bulk операций
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        // Оптимизации для PostgreSQL
        optionsBuilder.UseNpgsql(options =>
        {
            options.EnableRetryOnFailure(
                maxRetryCount: 3,
                maxRetryDelay: TimeSpan.FromSeconds(30),
                errorCodesToAdd: null);
        });

        // Настройки для bulk операций
        optionsBuilder.EnableSensitiveDataLogging(false);
        optionsBuilder.EnableDetailedErrors(false);
        
        if(_serviceProvider != null)
        {
            var logger = new LoggerFactory();
            var cacheService = _serviceProvider.GetService<ICacheService>();
            

            if (cacheService != null)
                optionsBuilder.AddInterceptors(new UniversalTimeConverterInterceptor(logger.CreateLogger<UniversalTimeConverterInterceptor>()));

            if (cacheService != null)
            {
                optionsBuilder.AddInterceptors(
                    new CacheInvalidationInterceptor(
                        cacheService,
                        logger.CreateLogger<CacheInvalidationInterceptor>()));
            }

        }

        base.OnConfiguring(optionsBuilder);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(PostgresDbContext).Assembly);

        modelBuilder.HasDefaultSchema("public");

        base.OnModelCreating(modelBuilder);

    }

    public DbSet<Organization> Organizations { get; set; }
    public DbSet<Role> Roles { get; set; }
    public DbSet<User> Users { get; set; }

}
