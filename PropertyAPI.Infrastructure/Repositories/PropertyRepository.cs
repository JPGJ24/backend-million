using MongoDB.Driver;
using PropertyAPI.Domain.Entities;
using PropertyAPI.Domain.Interfaces;
using PropertyAPI.Infrastructure.Configuration;
using Microsoft.Extensions.Options;

namespace PropertyAPI.Infrastructure.Repositories;

public class PropertyRepository : IPropertyRepository
{
    private readonly IMongoCollection<Property> _properties;

    public PropertyRepository(IOptions<MongoDbSettings> settings, IMongoDatabase database)
    {
        _properties = database.GetCollection<Property>(settings.Value.PropertiesCollectionName);
    }

    public async Task<IEnumerable<Property>> GetAllAsync()
    {
        return await _properties.Find(_ => true).ToListAsync();
    }

    public async Task<Property?> GetByIdAsync(string id)
    {
        return await _properties.Find(p => p.Id == id).FirstOrDefaultAsync();
    }

    public async Task<IEnumerable<Property>> GetByOwnerIdAsync(string ownerId)
    {
        return await _properties.Find(p => p.IdOwner == ownerId).ToListAsync();
    }

    public async Task<IEnumerable<Property>> SearchAsync(string? name, string? address, decimal? minPrice, decimal? maxPrice)
    {
        var filter = Builders<Property>.Filter.Empty;

        if (!string.IsNullOrEmpty(name))
        {
            filter &= Builders<Property>.Filter.Regex(p => p.Name, new MongoDB.Bson.BsonRegularExpression(name, "i"));
        }

        if (!string.IsNullOrEmpty(address))
        {
            filter &= Builders<Property>.Filter.Regex(p => p.Location.Address, new MongoDB.Bson.BsonRegularExpression(address, "i"));
        }

        if (minPrice.HasValue)
        {
            filter &= Builders<Property>.Filter.Gte(p => p.Price, minPrice.Value);
        }

        if (maxPrice.HasValue)
        {
            filter &= Builders<Property>.Filter.Lte(p => p.Price, maxPrice.Value);
        }

        return await _properties.Find(filter).ToListAsync();
    }

    public async Task<IEnumerable<Property>> SearchAdvancedAsync(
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
        List<string>? amenities)
    {
        var filter = Builders<Property>.Filter.Empty;

        if (!string.IsNullOrEmpty(name))
        {
            filter &= Builders<Property>.Filter.Regex(p => p.Name, new MongoDB.Bson.BsonRegularExpression(name, "i"));
        }

        if (!string.IsNullOrEmpty(city))
        {
            filter &= Builders<Property>.Filter.Regex(p => p.Location.City, new MongoDB.Bson.BsonRegularExpression(city, "i"));
        }

        if (!string.IsNullOrEmpty(zone))
        {
            filter &= Builders<Property>.Filter.Regex(p => p.Location.Zone, new MongoDB.Bson.BsonRegularExpression(zone, "i"));
        }

        if (minPrice.HasValue)
        {
            filter &= Builders<Property>.Filter.Gte(p => p.Price, minPrice.Value);
        }

        if (maxPrice.HasValue)
        {
            filter &= Builders<Property>.Filter.Lte(p => p.Price, maxPrice.Value);
        }

        if (!string.IsNullOrEmpty(priceType))
        {
            filter &= Builders<Property>.Filter.Eq(p => p.PriceType, priceType);
        }

        if (!string.IsNullOrEmpty(propertyType))
        {
            filter &= Builders<Property>.Filter.Eq(p => p.PropertyType, propertyType);
        }

        if (minBedrooms.HasValue)
        {
            filter &= Builders<Property>.Filter.Gte(p => p.Details.Bedrooms, minBedrooms.Value);
        }

        if (minBathrooms.HasValue)
        {
            filter &= Builders<Property>.Filter.Gte(p => p.Details.Bathrooms, minBathrooms.Value);
        }

        if (minArea.HasValue)
        {
            filter &= Builders<Property>.Filter.Gte(p => p.Details.Area, minArea.Value);
        }

        if (featured.HasValue)
        {
            filter &= Builders<Property>.Filter.Eq(p => p.Featured, featured.Value);
        }

        if (amenities != null && amenities.Any())
        {
            filter &= Builders<Property>.Filter.All(p => p.Amenities, amenities);
        }

        return await _properties.Find(filter).ToListAsync();
    }

    public async Task<Property> CreateAsync(Property property)
    {
        await _properties.InsertOneAsync(property);
        return property;
    }

    public async Task<Property?> UpdateAsync(string id, Property property)
    {
        property.UpdatedAt = DateTime.UtcNow;
        var result = await _properties.ReplaceOneAsync(p => p.Id == id, property);
        return result.IsAcknowledged && result.ModifiedCount > 0 ? property : null;
    }

    public async Task<bool> DeleteAsync(string id)
    {
        var result = await _properties.DeleteOneAsync(p => p.Id == id);
        return result.IsAcknowledged && result.DeletedCount > 0;
    }

    public async Task<bool> ExistsAsync(string id)
    {
        var count = await _properties.CountDocumentsAsync(p => p.Id == id);
        return count > 0;
    }
}
