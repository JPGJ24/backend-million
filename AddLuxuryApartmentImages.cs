using MongoDB.Driver;
using PropertyAPI.Domain.Entities;

// Config Mongo
var connectionString = "mongodb://localhost:27017";
var databaseName = "PropertyDB_Dev";

var client = new MongoClient(connectionString);
var database = client.GetDatabase(databaseName);

// Collection of images
var propertyImagesCollection = database.GetCollection<PropertyImage>("PropertyImages");

// ID of the luxury apartment
var propertyId = "68cda02d737816d73a8bbc73";

// Create specific images for luxury apartment
var luxuryApartmentImages = new List<PropertyImage>
{
    // Living room of luxury
    new PropertyImage
    {
        IdProperty = propertyId,
        File = "https://images.pexels.com/photos/1571463/pexels-photo-1571463.jpeg",
        Enabled = true
    },
    // Luxury kitchen with island
    new PropertyImage
    {
        IdProperty = propertyId,
        File = "https://images.pexels.com/photos/1571464/pexels-photo-1571464.jpeg",
        Enabled = true
    },
    // Main bathroom with marble
    new PropertyImage
    {
        IdProperty = propertyId,
        File = "https://images.pexels.com/photos/1571465/pexels-photo-1571465.jpeg",
        Enabled = true
    },
    // Main bedroom
    new PropertyImage
    {
        IdProperty = propertyId,
        File = "https://images.pexels.com/photos/1571466/pexels-photo-1571466.jpeg",
        Enabled = true
    },
    // Secondary bedroom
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
    // Secondary bathroom
    new PropertyImage
    {
        IdProperty = propertyId,
        File = "https://images.pexels.com/photos/1571469/pexels-photo-1571469.jpeg",
        Enabled = true
    },
    // Terrace with ocean view
    new PropertyImage
    {
        IdProperty = propertyId,
        File = "https://images.pexels.com/photos/1571470/pexels-photo-1571470.jpeg",
        Enabled = true
    },
    // Entertainment area
    new PropertyImage
    {
        IdProperty = propertyId,
        File = "https://images.pexels.com/photos/1571471/pexels-photo-1571471.jpeg",
        Enabled = true
    },
        // Gym of the building
    new PropertyImage
    {
        IdProperty = propertyId,
        File = "https://images.pexels.com/photos/1571472/pexels-photo-1571472.jpeg",
        Enabled = true
    }
};

try
{
    // Insert luxury apartment images
    await propertyImagesCollection.InsertManyAsync(luxuryApartmentImages);
    Console.WriteLine($"✅ Added {luxuryApartmentImages.Count} luxury apartment images");
    
    Console.WriteLine("\n🎉 Luxury apartment updated successfully!");
    Console.WriteLine($"📋 Summary of the apartment:");
    Console.WriteLine($"   - Name: Luxury 3BR Apartment for Rent");
    Console.WriteLine($"   - Price: $4,500 USD/month");
    Console.WriteLine($"   - Agent: Jennifer Martinez (Rating 4.7/5)");
    Console.WriteLine($"   - Total images: 12 (2 main + 10 luxury)");
    Console.WriteLine($"   - Amenidades: Ocean Views, Marble Finishes, High-End Appliances, etc.");
    Console.WriteLine($"\n🏢 Features of the apartment:");
    Console.WriteLine($"   - 3 dormitorios");
    Console.WriteLine($"   - 2 bathrooms");
    Console.WriteLine($"   - 140 m² area");
    Console.WriteLine($"   - Ocean view");
    Console.WriteLine($"   - Marble finishes");
    Console.WriteLine($"   - High-end appliances");
}
catch (Exception ex)
{
    Console.WriteLine($"❌ Error: {ex.Message}");
}
