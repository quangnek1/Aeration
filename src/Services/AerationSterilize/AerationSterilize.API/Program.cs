using System.Reflection;
using AerationSterilize.API.DependencyInjection.Extensions;
using AerationSterilize.API.Middleware;
using AerationSterilize.Application.DependencyInjection.Extensions;
using AerationSterilize.Infrastructure.DependencyInjection.Extensions;
using AerationSterilize.Persistence.DependencyInjection.Extensions;
using AerationSterilize.Persistence.DependencyInjection.Options;
using Common.Logging;
using FluentValidation;
using FluentValidation.AspNetCore;
using MicroElements.Swashbuckle.FluentValidation.AspNetCore;
using Serilog;

var builder = WebApplication.CreateBuilder(args);
builder.Host.UseSerilog(Serilogger.Configure);
Log.Information(messageTemplate: $"Starting {builder.Environment.EnvironmentName}...");

try
{
    // Add services to the container.

    builder.Services.AddControllers();
    // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
    builder.Services.AddTransient<ExceptionHandlingMiddleware>();

    //Add Configuration
    builder.Services.AddConfigureMediaR();
    builder.Services.ConfigureSqlServerRetryOptions(builder.Configuration.GetSection(nameof(SqlServerRetryOptions)));
    builder.Services.AddSqlConfiguration();
    builder.Services.AddRepositoryBaseConfiguration();
    builder.Services.AddInfrastructureConfiguration();
    builder.Services.AddConfigurationAutoMapper();


    builder.Services.AddValidatorsFromAssembly(
        Assembly.Load("AerationSterilize.Application"));

    builder.Services.AddFluentValidationAutoValidation();

    builder.Services
    .AddSwaggerGenNewtonsoftSupport()
    .AddFluentValidationRulesToSwagger()
    .AddEndpointsApiExplorer()
    .AddSwagger();


    builder.Services.AddApiVersioningConfiguration();
    builder.Services.AddConfigurationSettings(builder.Configuration);
    builder.Services.ConfigureCors(builder.Configuration);

    var app = builder.Build();

    // Configure the HTTP request pipeline.
    if (app.Environment.IsDevelopment() || builder.Environment.IsStaging())
    {
        app.ConfigureSwagger();
    }
    app.UseSerilogRequestLogging();
    app.UseCors("CorsPolicy");
    app.UseMiddleware<ExceptionHandlingMiddleware>();

    //app.UseHttpsRedirection();

    app.UseAuthorization();

    app.MapControllers();

    app.Run();

}
catch (Exception ex) when (ex.GetType().Name != "StopTheHostException")
{
    Log.Fatal(ex, "Unhandled exception");
}
finally
{
    Log.Information("Shutdown complete");
    Log.CloseAndFlush();
}
