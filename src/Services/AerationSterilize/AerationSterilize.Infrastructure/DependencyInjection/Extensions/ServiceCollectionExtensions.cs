using AerationSterilize.Application.Abstractions.Excel;
using AerationSterilize.Application.Abstractions.Identity;
using AerationSterilize.Infrastructure.Services.Excel;
using AerationSterilize.Infrastructure.Services.Identity;
using Microsoft.Extensions.DependencyInjection;

namespace AerationSterilize.Infrastructure.DependencyInjection.Extensions;
public static class ServiceCollectionExtensions
{
    public static void AddInfrastructureConfiguration(this IServiceCollection services)
        => services
        .AddScoped<IExcelReaderService, ExcelReaderService>()
        .AddScoped<ITokenServices, TokenServices>()
        .AddScoped<IIdentityService, IdentityService>()
        ;
}
