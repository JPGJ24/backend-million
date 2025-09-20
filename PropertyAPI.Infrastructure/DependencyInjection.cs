using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using PropertyAPI.Domain.Interfaces;
using PropertyAPI.Infrastructure.Configuration;
using PropertyAPI.Infrastructure.Data;
using PropertyAPI.Infrastructure.Repositories;

namespace PropertyAPI.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        // Configure MongoDB settings
        services.Configure<MongoDbSettings>(configuration.GetSection("MongoDbSettings"));
        
        // Register MongoDbSettings directly for repositories
        services.AddSingleton<MongoDbSettings>(provider =>
        {
            var settings = provider.GetRequiredService<IOptions<MongoDbSettings>>().Value;
            return settings;
        });

        // Register MongoDB context
        services.AddSingleton<IMongoDatabase>(provider =>
        {
            var settings = provider.GetRequiredService<IOptions<MongoDbSettings>>().Value;
            var client = new MongoDB.Driver.MongoClient(settings.ConnectionString);
            return client.GetDatabase(settings.DatabaseName);
        });

        // Register repositories
        services.AddScoped<IPropertyRepository, PropertyRepository>();
        services.AddScoped<IOwnerRepository, OwnerRepository>();
        services.AddScoped<IPropertyImageRepository, PropertyImageRepository>();
        services.AddScoped<IPropertyTraceRepository, PropertyTraceRepository>();

        return services;
    }
}
