using System.ComponentModel.DataAnnotations;

namespace Template.Infrastructure.Persistence.Configuration;


public class PostgresDatabaseSettings : IValidatableObject
{
    public string DBProvider { get; set; } = "postgresql";
    public string ConnectionString { get; set; } = string.Empty;
    public bool DbContextFactory { get; set; } = false;

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (string.IsNullOrEmpty(DBProvider))
        {
            yield return new ValidationResult(
                $"{nameof(PostgresDatabaseSettings)}.{nameof(DBProvider)} is not configured",
                new[] { nameof(DBProvider) });
        }

        if (string.IsNullOrEmpty(ConnectionString))
        {
            yield return new ValidationResult(
                $"{nameof(PostgresDatabaseSettings)}.{nameof(ConnectionString)} is not configured",
                new[] { nameof(ConnectionString) });
        }
    }
}
