using mogaHMS.Domain.Interfaces.Common;
using mogaHMS.Infrastructure.Reposatories;
using mogaHMS.Infrastructure.Services;
using Microsoft.Extensions.DependencyInjection;

namespace mogaHMS.Infrastructure;

public static class InfrastructureModuleDependencies
{
    public static IServiceCollection AddInfrastructureModuleDependencies(this IServiceCollection services)
    {
        services.AddScoped<ICurrentUserService, CurrentUserService>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));

        return services;
    }
}
