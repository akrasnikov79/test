using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Template.Domain.Entities;

namespace Template.Infrastructure.Persistence.EntityConfiguration.Postgres;

/// <summary>
/// <see cref="Role"/> configuration
/// </summary>
public class RoleConfiguration : IEntityTypeConfiguration<Role>
{
    /// <summary>
    ///     Configure <see cref="Role"/> entity in db
    /// </summary>
    /// <param name="builder"></param>
    public void Configure(EntityTypeBuilder<Role> builder)
    {
        builder.HasKey(r => r.Id);

        builder.Property(r => r.Name)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(r => r.Description)
            .HasMaxLength(500); 

        builder.HasMany(r => r.Organizations)
            .WithMany(m => m.Roles); 
    }
}
