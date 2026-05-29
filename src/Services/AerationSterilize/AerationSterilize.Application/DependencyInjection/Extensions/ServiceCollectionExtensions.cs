using AerationSterilize.Application.Behaviors;
using AerationSterilize.Application.Mapper;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;

namespace AerationSterilize.Application.DependencyInjection.Extensions;
public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddConfigureMediaR(this IServiceCollection services)
    {
        services
            .AddAutoMapper(typeof(ServiceCollectionExtensions).Assembly)
            .AddMediatR(cfg => cfg.RegisterServicesFromAssembly(AssemblyReference.Assembly))
            .AddValidatorsFromAssembly(Contracts.AssemblyReference.Assembly, includeInternalTypes: true)
            .AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationPipelineBehavior<,>))
            .AddTransient(typeof(IPipelineBehavior<,>), typeof(TransactionPipelineBehavior<,>))
            ;
        return services;
    }

    public static IServiceCollection AddConfigurationAutoMapper(this IServiceCollection services)
=> services.AddAutoMapper(typeof(ServiceProfile));

}
