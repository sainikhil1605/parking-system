using MediatR;
using Microsoft.Extensions.DependencyInjection;
using SmartParking.Application.Common.Validation;
using SmartParking.Application.Features.Auth;

namespace SmartParking.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(RegisterCommand).Assembly));
        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
        return services;
    }
}
