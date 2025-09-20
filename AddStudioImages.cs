using MongoDB.Driver;
using PropertyAPI.Domain.Entities;

// Config Mongo
var connectionString = "mongodb://localhost:27017";
var databaseName = "PropertyDB_Dev";

var client = new MongoClient(connectionString);
var database = client.GetDatabase(databaseName);

// Collection of images
var propertyImagesCollection = database.GetCollection<PropertyImage>("PropertyImages");

// ID of the studio
var propertyId = "68cda020737816d73a8bbc72";

// Create specific images for studio near the beach
var studioImages = new List<PropertyImage>
{
    // Interior view of the studio
    new PropertyImage
    {
        IdProperty = propertyId,
        File = "https://images.pexels.com/photos/1571463/pexels-photo-1571463.jpeg",
        Enabled = true
    },
    // Compact kitchen
    new PropertyImage
    {
        IdProperty = propertyId,
        File = "https://images.pexels.com/photos/1571464/pexels-photo-1571464.jpeg",
        Enabled = true
    },
    // Modern bathroom
    new PropertyImage
    {
        IdProperty = propertyId,
        File = "https://images.pexels.com/photos/1571465/pexels-photo-1571465.jpeg",
        Enabled = true
    },
    // Work/office area
    new PropertyImage
    {
        IdProperty = propertyId,
        File = "https://images.pexels.com/photos/1571466/pexels-photo-1571466.jpeg",
        Enabled = true
    },
    // View from the window to the beach
    new PropertyImage
    {
        IdProperty = propertyId,
        File = "https://images.pexels.com/photos/1571467/pexels-photo-1571467.jpeg",
        Enabled = true
    },
    // Rest area
    new PropertyImage
    {
        IdProperty = propertyId,
        File = "https://images.pexels.com/photos/1571468/pexels-photo-1571468.jpeg",
        Enabled = true
    },
    // Access to the beach
    new PropertyImage
    {
        IdProperty = propertyId,
        File = "https://images.pexels.com/photos/1571469/pexels-photo-1571469.jpeg",
        Enabled = true
    },
    // Shared terrace
    new PropertyImage
    {
        IdProperty = propertyId,
        File = "https://images.pexels.com/photos/1571470/pexels-photo-1571470.jpeg",
        Enabled = true
    }
};

try
{
    // Insert studio images
    await propertyImagesCollection.InsertManyAsync(studioImages);
    Console.WriteLine($"✅ Added {studioImages.Count} images for the studio");
    
    Console.WriteLine("\n🎉 Studio updated successfully!");
    Console.WriteLine($"📋 Summary of the studio:");
    Console.WriteLine($"   - Name: Cozy Studio Near Beach");
    Console.WriteLine($"   - Price: $2,500 USD/month");
    Console.WriteLine($"   - Agent: Robert Anderson (Rating 4.6/5)");
    Console.WriteLine($"   - Total images: 9 (1 main + 8 additional)");     
    Console.WriteLine($"   - Amenities: Beach Access, All Utilities Included, WiFi, etc.");
    Console.WriteLine($"\n🏖️ Features of the studio:");
    Console.WriteLine($"   - 0 bedrooms (studio)");
    Console.WriteLine($"   - 1 bathroom");
    Console.WriteLine($"   - 45 m² area");
    Console.WriteLine($"   - Direct access to the beach");
    Console.WriteLine($"   - All utilities included");
    Console.WriteLine($"   - Modern appliances");
}
catch (Exception ex)
{
    Console.WriteLine($"❌ Error: {ex.Message}");
}
