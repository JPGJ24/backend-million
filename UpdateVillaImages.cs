using MongoDB.Driver;
using PropertyAPI.Domain.Entities;

// MongoDB Configuration
var connectionString = "mongodb://localhost:27017";
var databaseName = "PropertyDB_Dev";

var client = new MongoClient(connectionString);
var database = client.GetDatabase(databaseName);

// Images Collection
var propertyImagesCollection = database.GetCollection<PropertyImage>("PropertyImages");

// Villa ID
var propertyId = "68cda03b737816d73a8bbc74";

// Create additional specific images for the villa
var villaImages = new List<PropertyImage>
{
    new PropertyImage
    {
        IdProperty = propertyId,
        File = "https://images.pexels.com/photos/1571476/pexels-photo-1571476.jpeg",
        Enabled = true
    },
    new PropertyImage
    {
        IdProperty = propertyId,
        File = "https://images.pexels.com/photos/1571477/pexels-photo-1571477.jpeg",
        Enabled = true
    },
    new PropertyImage
    {
        IdProperty = propertyId,
        File = "https://images.pexels.com/photos/1571478/pexels-photo-1571478.jpeg",
        Enabled = true
    },
    new PropertyImage
    {
        IdProperty = propertyId,
        File = "https://images.pexels.com/photos/1571479/pexels-photo-1571479.jpeg",
        Enabled = true
    },
    new PropertyImage
    {
        IdProperty = propertyId,
        File = "https://images.pexels.com/photos/1571480/pexels-photo-1571480.jpeg",
        Enabled = true
    }
};

try
{
    // Insert additional images
    await propertyImagesCollection.InsertManyAsync(villaImages);
    Console.WriteLine($"✅ Added {villaImages.Count} additional images for the villa");
    
    Console.WriteLine("\n🎉 Villa updated successfully!");
    Console.WriteLine($"📋 Villa summary:");
    Console.WriteLine($"   - Name: Exclusive Waterfront Villa");
    Console.WriteLine($"   - Price: $3,500,000 USD");
    Console.WriteLine($"   - Agent: Alexander Williams (Rating 4.9/5)");
    Console.WriteLine($"   - Total images: 8 (3 main + 5 additional)");
    Console.WriteLine($"   - Amenities: Waterfront, Private Dock, Private Pool, etc.");
}
catch (Exception ex)
{
    Console.WriteLine($"❌ Error: {ex.Message}");
}
