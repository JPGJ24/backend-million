using MongoDB.Driver;
using PropertyAPI.Domain.Entities;

// MongoDB Configuration
var connectionString = "mongodb://localhost:27017";
var databaseName = "PropertyDB_Dev";

var client = new MongoClient(connectionString);
var database = client.GetDatabase(databaseName);

// Collections
var propertyImagesCollection = database.GetCollection<PropertyImage>("PropertyImages");
var propertyTracesCollection = database.GetCollection<PropertyTrace>("PropertyTraces");

// Property IDs
var propertyIds = new[]
{
    "68cda012737816d73a8bbc71", // Property 3 - Sale
    "68cda020737816d73a8bbc72", // Property 4 - Rent
    "68cda02d737816d73a8bbc73", // Property 5 - Rent
    "68cda03b737816d73a8bbc74"  // Property 6 - Sale
};

var propertyNames = new[]
{
    "Modern Condo with City Views",
    "Cozy Studio Near Beach",
    "Luxury 3BR Apartment for Rent",
    "Exclusive Waterfront Villa"
};

try
{
    // Create additional images for each property
    for (int i = 0; i < propertyIds.Length; i++)
    {
        var propertyId = propertyIds[i];
        var propertyName = propertyNames[i];
        
        var additionalImages = new List<PropertyImage>
        {
            new PropertyImage
            {
                IdProperty = propertyId,
                File = $"https://images.pexels.com/photos/157147{i + 9}/pexels-photo-157147{i + 9}.jpeg",
                Enabled = true
            },
            new PropertyImage
            {
                IdProperty = propertyId,
                File = $"https://images.pexels.com/photos/157148{i}/pexels-photo-157148{i}.jpeg",
                Enabled = true
            },
            new PropertyImage
            {
                IdProperty = propertyId,
                File = $"https://images.pexels.com/photos/157149{i}/pexels-photo-157149{i}.jpeg",
                Enabled = true
            }
        };

        await propertyImagesCollection.InsertManyAsync(additionalImages);
        Console.WriteLine($"✅ Created {additionalImages.Count} images for: {propertyName}");
    }

    // Create traces only for sale properties (properties 3 and 6)
    var salePropertyTraces = new List<PropertyTrace>
    {
        // Property 3 - Modern Condo
        new PropertyTrace
        {
            IdProperty = propertyIds[0],
            DateSale = new DateTime(2021, 3, 15),
            Name = "Initial Sale - Developer",
            Value = 650000,
            Tax = 65000
        },
        new PropertyTrace
        {
            IdProperty = propertyIds[0],
            DateSale = new DateTime(2022, 8, 20),
            Name = "First Resale - Investor",
            Value = 700000,
            Tax = 70000
        },
        
        // Property 6 - Waterfront Villa
        new PropertyTrace
        {
            IdProperty = propertyIds[3],
            DateSale = new DateTime(2017, 6, 10),
            Name = "Initial Sale - Developer",
            Value = 2800000,
            Tax = 280000
        },
        new PropertyTrace
        {
            IdProperty = propertyIds[3],
            DateSale = new DateTime(2019, 11, 25),
            Name = "First Resale - Luxury Buyer",
            Value = 3200000,
            Tax = 320000
        },
        new PropertyTrace
        {
            IdProperty = propertyIds[3],
            DateSale = new DateTime(2022, 4, 12),
            Name = "Second Resale - High-End Investor",
            Value = 3400000,
            Tax = 340000
        }
    };

    await propertyTracesCollection.InsertManyAsync(salePropertyTraces);
    Console.WriteLine($"✅ Created {salePropertyTraces.Count} traces for sale properties");

    Console.WriteLine("\n🎉 All properties completed successfully!");
    Console.WriteLine($"📋 Total summary:");
    Console.WriteLine($"   - Owners: 6");
    Console.WriteLine($"   - Properties: 6 (3 sale, 3 rent)");
    Console.WriteLine($"   - Additional images: 12 (3 per property)");
    Console.WriteLine($"   - Sale traces: 5 (only sale properties)");
}
catch (Exception ex)
{
    Console.WriteLine($"❌ Error: {ex.Message}");
}