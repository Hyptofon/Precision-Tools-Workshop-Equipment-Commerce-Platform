using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Torq.Application.Common.Behaviors;

namespace Torq.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddTorqApplication(this IServiceCollection services)
    {
        var assembly = typeof(DependencyInjection).Assembly;
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(assembly));
        services.AddValidatorsFromAssembly(assembly);
        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
        return services;
    }
}
