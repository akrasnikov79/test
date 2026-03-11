using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Template.Domain.Entities;

namespace Template.Infrastructure.Persistence.EntityConfiguration.Postgres;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        // Настройка имени таблицы
        builder.ToTable("users");
        
        // Настройка первичного ключа
        builder.HasKey(u => u.Id);

        // Настройка полей
        builder.Property(u => u.Login)
               .HasMaxLength(100);

        builder.Property(u => u.Name)
               .HasMaxLength(200);

        

        builder.HasMany(u => u.Organizations)
               .WithMany(o => o.Users);

        // Индексы
        builder.HasIndex(u => u.Login).IsUnique();
        
    }
}
