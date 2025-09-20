using MongoDB.Driver;
using PropertyAPI.Domain.Entities;
using PropertyAPI.Domain.Interfaces;
using PropertyAPI.Infrastructure.Configuration;

namespace PropertyAPI.Infrastructure.Repositories;

public class PropertyTraceRepository : IPropertyTraceRepository
{
    private readonly IMongoCollection<PropertyTrace> _propertyTraces;

    public PropertyTraceRepository(MongoDbSettings settings)
    {
        var client = new MongoClient(settings.ConnectionString);
        var database = client.GetDatabase(settings.DatabaseName);
        _propertyTraces = database.GetCollection<PropertyTrace>("PropertyTraces");
    }

    public async Task<IEnumerable<PropertyTrace>> GetAllAsync()
    {
        return await _propertyTraces.Find(_ => true).ToListAsync();
    }

    public async Task<PropertyTrace?> GetByIdAsync(string id)
    {
        return await _propertyTraces.Find(p => p.Id == id).FirstOrDefaultAsync();
    }

    public async Task<IEnumerable<PropertyTrace>> GetByPropertyIdAsync(string propertyId)
    {
        return await _propertyTraces.Find(p => p.IdProperty == propertyId).ToListAsync();
    }

    public async Task<PropertyTrace> CreateAsync(PropertyTrace propertyTrace)
    {
        await _propertyTraces.InsertOneAsync(propertyTrace);
        return propertyTrace;
    }

    public async Task<PropertyTrace?> UpdateAsync(string id, PropertyTrace propertyTrace)
    {
        propertyTrace.UpdatedAt = DateTime.UtcNow;
        var result = await _propertyTraces.ReplaceOneAsync(p => p.Id == id, propertyTrace);
        return result.IsAcknowledged && result.ModifiedCount > 0 ? propertyTrace : null;
    }

    public async Task<bool> DeleteAsync(string id)
    {
        var result = await _propertyTraces.DeleteOneAsync(p => p.Id == id);
        return result.IsAcknowledged && result.DeletedCount > 0;
    }

    public async Task<bool> ExistsAsync(string id)
    {
        var count = await _propertyTraces.CountDocumentsAsync(p => p.Id == id);
        return count > 0;
    }
}

