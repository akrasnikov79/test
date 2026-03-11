using Microsoft.Extensions.DependencyInjection;

namespace Template.Infrastructure.BackgroundJobs.Interfaces;

public interface IStorageConfigurator
{
    void Configure(IServiceCollection services);
}