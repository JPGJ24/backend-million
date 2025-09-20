using MongoDB.Driver;
using PropertyAPI.Domain.Entities;
using PropertyAPI.Domain.Interfaces;
using PropertyAPI.Infrastructure.Configuration;

namespace PropertyAPI.Infrastructure.Repositories;

public class PropertyImageRepository : IPropertyImageRepository
{
    private readonly IMongoCollection<PropertyImage> _propertyImages;

    public PropertyImageRepository(MongoDbSettings settings)
    {
        var client = new MongoClient(settings.ConnectionString);
        var database = client.GetDatabase(settings.DatabaseName);
        _propertyImages = database.GetCollection<PropertyImage>("PropertyImages");
    }

    public async Task<IEnumerable<PropertyImage>> GetAllAsync()
    {
        return await _propertyImages.Find(_ => true).ToListAsync();
    }

    public async Task<PropertyImage?> GetByIdAsync(string id)
    {
        return await _propertyImages.Find(p => p.Id == id).FirstOrDefaultAsync();
    }

    public async Task<IEnumerable<PropertyImage>> GetByPropertyIdAsync(string propertyId)
    {
        return await _propertyImages.Find(p => p.IdProperty == propertyId).ToListAsync();
    }

    public async Task<PropertyImage> CreateAsync(PropertyImage propertyImage)
    {
        await _propertyImages.InsertOneAsync(propertyImage);
        return propertyImage;
    }

    public async Task<PropertyImage?> UpdateAsync(string id, PropertyImage propertyImage)
    {
        propertyImage.UpdatedAt = DateTime.UtcNow;
        var result = await _propertyImages.ReplaceOneAsync(p => p.Id == id, propertyImage);
        return result.IsAcknowledged && result.ModifiedCount > 0 ? propertyImage : null;
    }

    public async Task<bool> DeleteAsync(string id)
    {
        var result = await _propertyImages.DeleteOneAsync(p => p.Id == id);
        return result.IsAcknowledged && result.DeletedCount > 0;
    }

    public async Task<bool> ExistsAsync(string id)
    {
        var count = await _propertyImages.CountDocumentsAsync(p => p.Id == id);
        return count > 0;
    }
}

