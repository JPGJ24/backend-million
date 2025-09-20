using PropertyAPI.Domain.Entities;

namespace PropertyAPI.Domain.Interfaces;

public interface IPropertyRepository
{
    Task<IEnumerable<Property>> GetAllAsync();
    Task<Property?> GetByIdAsync(string id);
    Task<IEnumerable<Property>> GetByOwnerIdAsync(string ownerId);
    Task<IEnumerable<Property>> SearchAsync(string? name, string? address, decimal? minPrice, decimal? maxPrice);
    Task<IEnumerable<Property>> SearchAdvancedAsync(
        string? name, 
        string? city, 
        string? zone, 
        decimal? minPrice, 
        decimal? maxPrice, 
        string? priceType, 
        string? propertyType, 
        int? minBedrooms, 
        int? minBathrooms, 
        decimal? minArea, 
        bool? featured, 
        List<string>? amenities);
    Task<Property> CreateAsync(Property property);
    Task<Property?> UpdateAsync(string id, Property property);
    Task<bool> DeleteAsync(string id);
    Task<bool> ExistsAsync(string id);
}
