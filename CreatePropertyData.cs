using MongoDB.Driver;
using PropertyAPI.Domain.Entities;
using PropertyAPI.Infrastructure.Configuration;

// Configuración de MongoDB
var connectionString = "mongodb://localhost:27017";
var databaseName = "PropertyDB_Dev";

var client = new MongoClient(connectionString);
var database = client.GetDatabase(databaseName);

// Colecciones
var propertyImagesCollection = database.GetCollection<PropertyImage>("PropertyImages");
var propertyTracesCollection = database.GetCollection<PropertyTrace>("PropertyTraces");

// ID de la propiedad creada
var propertyId = "68cd9ac9e063c52fe2bd3978";

// Crear imágenes adicionales para la propiedad
var additionalImages = new List<PropertyImage>
{
    new PropertyImage
    {
        IdProperty = propertyId,
        File = "https://images.pexels.com/photos/1571463/pexels-photo-1571463.jpeg",
        Enabled = true
    },
    new PropertyImage
    {
        IdProperty = propertyId,
        File = "https://images.pexels.com/photos/1571464/pexels-photo-1571464.jpeg",
        Enabled = true
    },
    new PropertyImage
    {
        IdProperty = propertyId,
        File = "https://images.pexels.com/photos/1571465/pexels-photo-1571465.jpeg",
        Enabled = true
    },
    new PropertyImage
    {
        IdProperty = propertyId,
        File = "https://images.pexels.com/photos/1571466/pexels-photo-1571466.jpeg",
        Enabled = true
    },
    new PropertyImage
    {
        IdProperty = propertyId,
        File = "https://images.pexels.com/photos/1571467/pexels-photo-1571467.jpeg",
        Enabled = true
    }
};

// Crear trazas de la propiedad (historial de ventas)
var propertyTraces = new List<PropertyTrace>
{
    new PropertyTrace
    {
        IdProperty = propertyId,
        DateSale = new DateTime(2018, 6, 15),
        Name = "Venta inicial - Constructora",
        Value = 650000000,
        Tax = 65000000
    },
    new PropertyTrace
    {
        IdProperty = propertyId,
        DateSale = new DateTime(2020, 3, 22),
        Name = "Primera reventa - Inversionista",
        Value = 720000000,
        Tax = 72000000
    },
    new PropertyTrace
    {
        IdProperty = propertyId,
        DateSale = new DateTime(2022, 11, 8),
        Name = "Segunda reventa - Familia",
        Value = 780000000,
        Tax = 78000000
    }
};

try
{
    // Insert images
    await propertyImagesCollection.InsertManyAsync(additionalImages);
    Console.WriteLine($"✅ Created {additionalImages.Count} additional images for property {propertyId}");

    // Insert traces
    await propertyTracesCollection.InsertManyAsync(propertyTraces);
    Console.WriteLine($"✅ Created {propertyTraces.Count} traces for property {propertyId}");

    Console.WriteLine("\n🎉 Complete property created successfully!");
    Console.WriteLine($"📋 Summary:");
    Console.WriteLine($"   - Owner: Juan Pablo Gallego");
    Console.WriteLine($"   - Property: Modern Apartment in Zona Rosa");
    Console.WriteLine($"   - Total images: {additionalImages.Count + 3} (3 in property + {additionalImages.Count} additional)");
    Console.WriteLine($"   - Sales traces: {propertyTraces.Count}");
}
catch (Exception ex)
{
    Console.WriteLine($"❌ Error: {ex.Message}");
}
