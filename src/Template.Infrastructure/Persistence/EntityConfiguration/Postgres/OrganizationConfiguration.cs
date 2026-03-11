using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Template.Domain.Entities;

namespace Template.Infrastructure.Persistence.EntityConfiguration.Postgres;

public class OrganizationConfiguration : IEntityTypeConfiguration<Organization>
{
    public void Configure(EntityTypeBuilder<Organization> builder)
    {
        builder.HasKey(o => o.Id); 
        

        // Связь Organization -> Users (многие ко многим)
        builder.HasMany(o => o.Users)
            .WithMany(u => u.Organizations);

        // Связь Organization -> Roles (один ко многим)
        builder.HasMany(o => o.Roles)
            .WithMany(u => u.Organizations);

       
    }
}
