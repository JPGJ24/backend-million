namespace PropertyAPI.Application.DTOs;

public class PropertyDto
{
    public string Id { get; set; } = string.Empty;
    public string IdOwner { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string PriceType { get; set; } = string.Empty; // "sale" | "rent"
    public string Currency { get; set; } = "USD";
    public List<string> Images { get; set; } = new();
    public LocationDto Location { get; set; } = new();
    public PropertyDetailsDto Details { get; set; } = new();
    public List<string> Amenities { get; set; } = new();
    public string PropertyType { get; set; } = string.Empty; // "apartment" | "house" | "office" | "commercial"
    public string CodeInternal { get; set; } = string.Empty;
    public int? Year { get; set; }
    public AgentDto Agent { get; set; } = new();
    public bool Featured { get; set; } = false;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public OwnerDto? Owner { get; set; }
}

public class LocationDto
{
    public string City { get; set; } = string.Empty;
    public string Zone { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public double Lat { get; set; }
    public double Lng { get; set; }
}

public class PropertyDetailsDto
{
    public decimal Area { get; set; }
    public int Bedrooms { get; set; }
    public int Bathrooms { get; set; }
    public int Parking { get; set; }
    public int? YearBuilt { get; set; }
}

public class AgentDto
{
    public string Name { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Image { get; set; } = string.Empty;
    public decimal Rating { get; set; }
    public int Properties { get; set; }
}

public class CreatePropertyDto
{
    public string IdOwner { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string PriceType { get; set; } = string.Empty;
    public string Currency { get; set; } = "USD";
    public List<string> Images { get; set; } = new();
    public LocationDto Location { get; set; } = new();
    public PropertyDetailsDto Details { get; set; } = new();
    public List<string> Amenities { get; set; } = new();
    public string PropertyType { get; set; } = string.Empty;
    public string CodeInternal { get; set; } = string.Empty;
    public int? Year { get; set; }
    public AgentDto Agent { get; set; } = new();
    public bool Featured { get; set; } = false;
}

public class UpdatePropertyDto
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string PriceType { get; set; } = string.Empty;
    public string Currency { get; set; } = "USD";
    public List<string> Images { get; set; } = new();
    public LocationDto Location { get; set; } = new();
    public PropertyDetailsDto Details { get; set; } = new();
    public List<string> Amenities { get; set; } = new();
    public string PropertyType { get; set; } = string.Empty;
    public string CodeInternal { get; set; } = string.Empty;
    public int? Year { get; set; }
    public AgentDto Agent { get; set; } = new();
    public bool Featured { get; set; } = false;
}

public class PropertySearchDto
{
    public string? Name { get; set; }
    public string? City { get; set; }
    public string? Zone { get; set; }
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }
    public string? PriceType { get; set; }
    public string? PropertyType { get; set; }
    public int? MinBedrooms { get; set; }
    public int? MinBathrooms { get; set; }
    public decimal? MinArea { get; set; }
    public bool? Featured { get; set; }
    public List<string>? Amenities { get; set; }
}
