using FougeraClub.Application.Abstractions;
using FougeraClub.Infrastructure.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace FougeraClub.Infrastructure.DependencyInjection;

public static class InfrastructureServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddSingleton<ISalaryRepository, InMemorySalaryRepository>();
        return services;
    }
}
