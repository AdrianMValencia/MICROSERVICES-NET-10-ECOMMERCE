using eCommerce.ProductsService.Application.Interfaces.Messaging;
using eCommerce.ProductsService.Application.Interfaces.Persistence;
using eCommerce.ProductsService.Application.Interfaces.Services;
using eCommerce.ProductsService.Infrastructure.Messaging;
using eCommerce.ProductsService.Infrastructure.Persistence.Context;
using eCommerce.ProductsService.Infrastructure.Persistence.Repositories;
using eCommerce.ProductsService.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace eCommerce.ProductsService.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services,
        ConfigurationManager configuration)
    {
        var assembly = typeof(ApplicationDbContext).Assembly.FullName;

        string connectionStringTemplate = configuration.GetConnectionString("ProductsServiceConnection")!;

        string connectionString = connectionStringTemplate
            .Replace("$MYSQL_HOST", Environment.GetEnvironmentVariable("MYSQL_HOST"))
            .Replace("$MYSQL_PASSWORD", Environment.GetEnvironmentVariable("MYSQL_PASSWORD"))
            .Replace("$MYSQL_DATABASE", Environment.GetEnvironmentVariable("MYSQL_DATABASE"))
            .Replace("$MYSQL_PORT", Environment.GetEnvironmentVariable("MYSQL_PORT"))
            .Replace("$MYSQL_USER", Environment.GetEnvironmentVariable("MYSQL_USER"));

        services.AddDbContext<ApplicationDbContext>(
            options => options.UseMySQL(connectionString,
            x => x.MigrationsAssembly(assembly)));

        services.AddScoped<IProductRepository, ProductRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddTransient<IOrderingQuery, OrderingQuery>();
        services.AddTransient<IRabbitMQPublisher, RabbitMQPublisher>();

        return services;
    }
}
