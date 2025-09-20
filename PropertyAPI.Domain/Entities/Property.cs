using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace PropertyAPI.Domain.Entities;

public class Property
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string Id { get; set; } = string.Empty;

    [BsonElement("idOwner")]
    public string IdOwner { get; set; } = string.Empty;

    [BsonElement("name")]
    public string Name { get; set; } = string.Empty;

    [BsonElement("description")]
    public string Description { get; set; } = string.Empty;

    [BsonElement("price")]
    public decimal Price { get; set; }

    [BsonElement("priceType")]
    public string PriceType { get; set; } = string.Empty; // "sale" | "rent"

    [BsonElement("currency")]
    public string Currency { get; set; } = "USD";

    [BsonElement("images")]
    public List<string> Images { get; set; } = new();

    [BsonElement("location")]
    public Location Location { get; set; } = new();

    [BsonElement("details")]
    public PropertyDetails Details { get; set; } = new();

    [BsonElement("amenities")]
    public List<string> Amenities { get; set; } = new();

    [BsonElement("propertyType")]
    public string PropertyType { get; set; } = string.Empty; // "apartment" | "house" | "office" | "commercial"

    [BsonElement("codeInternal")]
    public string CodeInternal { get; set; } = string.Empty;

    [BsonElement("year")]
    public int? Year { get; set; }

    [BsonElement("agent")]
    public Agent Agent { get; set; } = new();

    [BsonElement("featured")]
    public bool Featured { get; set; } = false;

    [BsonElement("createdAt")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [BsonElement("updatedAt")]
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}

public class Location
{
    [BsonElement("city")]
    public string City { get; set; } = string.Empty;

    [BsonElement("zone")]
    public string Zone { get; set; } = string.Empty;

    [BsonElement("address")]
    public string Address { get; set; } = string.Empty;

    [BsonElement("lat")]
    public double Lat { get; set; }

    [BsonElement("lng")]
    public double Lng { get; set; }
}

public class PropertyDetails
{
    [BsonElement("area")]
    public decimal Area { get; set; }

    [BsonElement("bedrooms")]
    public int Bedrooms { get; set; }

    [BsonElement("bathrooms")]
    public int Bathrooms { get; set; }

    [BsonElement("parking")]
    public int Parking { get; set; }

    [BsonElement("yearBuilt")]
    public int? YearBuilt { get; set; }
}

public class Agent
{
    [BsonElement("name")]
    public string Name { get; set; } = string.Empty;

    [BsonElement("phone")]
    public string Phone { get; set; } = string.Empty;

    [BsonElement("email")]
    public string Email { get; set; } = string.Empty;

    [BsonElement("image")]
    public string Image { get; set; } = string.Empty;

    [BsonElement("rating")]
    public decimal Rating { get; set; }

    [BsonElement("properties")]
    public int Properties { get; set; }
}
