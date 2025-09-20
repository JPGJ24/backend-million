using MongoDB.Driver;
using PropertyAPI.Domain.Entities;
using PropertyAPI.Domain.Interfaces;
using PropertyAPI.Infrastructure.Configuration;
using Microsoft.Extensions.Options;

namespace PropertyAPI.Infrastructure.Repositories;

public class OwnerRepository : IOwnerRepository
{
    private readonly IMongoCollection<Owner> _owners;

    public OwnerRepository(IOptions<MongoDbSettings> settings, IMongoDatabase database)
    {
        _owners = database.GetCollection<Owner>(settings.Value.OwnersCollectionName);
    }

    public async Task<IEnumerable<Owner>> GetAllAsync()
    {
        return await _owners.Find(_ => true).ToListAsync();
    }

    public async Task<Owner?> GetByIdAsync(string id)
    {
        return await _owners.Find(o => o.Id == id).FirstOrDefaultAsync();
    }

    public async Task<Owner> CreateAsync(Owner owner)
    {
        await _owners.InsertOneAsync(owner);
        return owner;
    }

    public async Task<Owner?> UpdateAsync(string id, Owner owner)
    {
        owner.UpdatedAt = DateTime.UtcNow;
        var result = await _owners.ReplaceOneAsync(o => o.Id == id, owner);
        return result.IsAcknowledged && result.ModifiedCount > 0 ? owner : null;
    }

    public async Task<bool> DeleteAsync(string id)
    {
        var result = await _owners.DeleteOneAsync(o => o.Id == id);
        return result.IsAcknowledged && result.DeletedCount > 0;
    }

    public async Task<bool> ExistsAsync(string id)
    {
        var count = await _owners.CountDocumentsAsync(o => o.Id == id);
        return count > 0;
    }
}

