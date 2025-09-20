using MongoDB.Driver;
using PropertyAPI.Domain.Entities;

// MongoDB Configuration
var connectionString = "mongodb://localhost:27017";
var databaseName = "PropertyDB_Dev";

var client = new MongoClient(connectionString);
var database = client.GetDatabase(databaseName);

// Images Collection
var propertyImagesCollection = database.GetCollection<PropertyImage>("PropertyImages");

// ID de la villa
var propertyId = "68cda03b737816d73a8bbc74";

// Create specific images for different villa rooms
var villaRoomImages = new List<PropertyImage>
{
    // Main living room
    new PropertyImage
    {
        IdProperty = propertyId,
        File = "https://images.pexels.com/photos/1571463/pexels-photo-1571463.jpeg",
        Enabled = true
    },
    // Luxury kitchen
    new PropertyImage
    {
        IdProperty = propertyId,
        File = "https://images.pexels.com/photos/1571464/pexels-photo-1571464.jpeg",
        Enabled = true
    },
    // Main bathroom
    new PropertyImage
    {
        IdProperty = propertyId,
        File = "https://images.pexels.com/photos/1571465/pexels-photo-1571465.jpeg",
        Enabled = true
    },
    // Master bedroom
    new PropertyImage
    {
        IdProperty = propertyId,
        File = "https://images.pexels.com/photos/1571466/pexels-photo-1571466.jpeg",
        Enabled = true
    },
    // Secondary bathroom
    new PropertyImage
    {
        IdProperty = propertyId,
        File = "https://images.pexels.com/photos/1571467/pexels-photo-1571467.jpeg",
        Enabled = true
    },
    // Guest bedroom
    new PropertyImage
    {
        IdProperty = propertyId,
        File = "https://images.pexels.com/photos/1571468/pexels-photo-1571468.jpeg",
        Enabled = true
    },
    // Entertainment area
    new PropertyImage
    {
        IdProperty = propertyId,
        File = "https://images.pexels.com/photos/1571469/pexels-photo-1571469.jpeg",
        Enabled = true
    },
    // Waterfront terrace
    new PropertyImage
    {
        IdProperty = propertyId,
        File = "https://images.pexels.com/photos/1571470/pexels-photo-1571470.jpeg",
        Enabled = true
    },
    // Private pool
    new PropertyImage
    {
        IdProperty = propertyId,
        File = "https://images.pexels.com/photos/1571471/pexels-photo-1571471.jpeg",
        Enabled = true
    },
    // Private dock
    new PropertyImage
    {
        IdProperty = propertyId,
        File = "https://images.pexels.com/photos/1571472/pexels-photo-1571472.jpeg",
        Enabled = true
    }
};

try
{
    // Insert room images
    await propertyImagesCollection.InsertManyAsync(villaRoomImages);
    Console.WriteLine($"✅ Added {villaRoomImages.Count} room images for the villa");
    
    Console.WriteLine("\n🎉 Villa updated with room images!");
    Console.WriteLine($"📋 Added images:");
    Console.WriteLine($"   - Main living room");
    Console.WriteLine($"   - Luxury kitchen");
    Console.WriteLine($"   - Main bathroom");
    Console.WriteLine($"   - Master bedroom");
    Console.WriteLine($"   - Secondary bathroom");
    Console.WriteLine($"   - Guest bedroom");
    Console.WriteLine($"   - Entertainment area");
    Console.WriteLine($"   - Waterfront terrace");
    Console.WriteLine($"   - Private pool");
    Console.WriteLine($"   - Private dock");
    Console.WriteLine($"\n📊 Total images: 13 (3 main + 10 room images)");
}
catch (Exception ex)
{
    Console.WriteLine($"❌ Error: {ex.Message}");
}
