using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using PropertyAPI.Application.Mappings;
using PropertyAPI.Application.Services;
using PropertyAPI.Application.Validators;

namespace PropertyAPI.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        // Add AutoMapper
        services.AddAutoMapper(typeof(MappingProfile));

        // Add FluentValidation
        services.AddValidatorsFromAssemblyContaining<CreatePropertyDtoValidator>();

        // Add services
        services.AddScoped<IPropertyService, PropertyService>();
        services.AddScoped<IOwnerService, OwnerService>();

        return services;
    }
}
