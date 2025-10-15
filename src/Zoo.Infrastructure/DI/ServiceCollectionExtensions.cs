using Microsoft.Extensions.DependencyInjection;
using Zoo.Domain.Core;
using Zoo.Domain.Vet;

namespace Zoo.Infrastructure.DI;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddZoo(this IServiceCollection services, Func<IServiceProvider, IHealthCheckPolicy> healthPolicyFactory)
    {
        services.AddSingleton<IZoo, Zoo.Domain.Core.Zoo>();
        services.AddSingleton<IVetClinic, VetClinic>();
        services.AddSingleton<IHealthCheckPolicy>(sp => healthPolicyFactory(sp));
        return services;
    }
}
