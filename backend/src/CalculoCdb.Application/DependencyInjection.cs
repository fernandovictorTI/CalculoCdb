using CalculoCDB.Application.Settings;
using CalculoCDB.Application.Strategies;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System.Diagnostics.CodeAnalysis;
using Wolverine;
using Wolverine.FluentValidation;

namespace CalculoCDB.Application;

[ExcludeFromCodeCoverage]
public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<CdbRatesSettings>(configuration.GetSection(CdbRatesSettings.SectionName));

        services.AddScoped<IMonthlyRateStrategy, CdbMonthlyRateStrategy>();

        services.AddScoped<ITaxStrategy, IrTaxStrategy>();
        services.AddScoped<AggregateTaxStrategy>();

        return services;
    }

    public static IHostBuilder AddWolverineServices(this IHostBuilder hostBuilder)
    {
        return hostBuilder.UseWolverine(opts =>
        {
            opts.Discovery.IncludeAssembly(ApplicationAssemblyReference.Assembly);
            opts.UseFluentValidation();
        });
    }
}
