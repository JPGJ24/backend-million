using Microsoft.AspNetCore.Mvc;
using PropertyAPI.Application.DTOs;
using PropertyAPI.Application.Services;

namespace PropertyAPI.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PropertiesController : ControllerBase
{
    private readonly IPropertyService _propertyService;

    public PropertiesController(IPropertyService propertyService)
    {
        _propertyService = propertyService;
    }

    /// <summary>
    /// Gets all properties
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<ApiResponse<IEnumerable<PropertyDto>>>> GetAllProperties()
    {
        var result = await _propertyService.GetAllPropertiesAsync();
        return result.Success ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Gets a property by ID
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponse<PropertyDto?>>> GetPropertyById(string id)
    {
        var result = await _propertyService.GetPropertyByIdAsync(id);
        return result.Success ? Ok(result) : NotFound(result);
    }

    /// <summary>
    /// Gets properties by owner ID
    /// </summary>
    [HttpGet("owner/{ownerId}")]
    public async Task<ActionResult<ApiResponse<IEnumerable<PropertyDto>>>> GetPropertiesByOwner(string ownerId)
    {
        var result = await _propertyService.GetPropertiesByOwnerAsync(ownerId);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Searches properties with filters
    /// </summary>
    [HttpGet("search")]
    public async Task<ActionResult<ApiResponse<IEnumerable<PropertyDto>>>> SearchProperties(
        [FromQuery] string? name,
        [FromQuery] string? city,
        [FromQuery] string? zone,
        [FromQuery] decimal? minPrice,
        [FromQuery] decimal? maxPrice,
        [FromQuery] string? priceType,
        [FromQuery] string? propertyType,
        [FromQuery] int? minBedrooms,
        [FromQuery] int? minBathrooms,
        [FromQuery] decimal? minArea,
        [FromQuery] bool? featured,
        [FromQuery] string? amenities)
    {
        var amenitiesList = !string.IsNullOrEmpty(amenities) 
            ? amenities.Split(',').Select(a => a.Trim()).ToList() 
            : null;

        var searchDto = new PropertySearchDto
        {
            Name = name,
            City = city,
            Zone = zone,
            MinPrice = minPrice,
            MaxPrice = maxPrice,
            PriceType = priceType,
            PropertyType = propertyType,
            MinBedrooms = minBedrooms,
            MinBathrooms = minBathrooms,
            MinArea = minArea,
            Featured = featured,
            Amenities = amenitiesList
        };

        var result = await _propertyService.SearchPropertiesAsync(searchDto);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Creates a new property
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<ApiResponse<PropertyDto>>> CreateProperty([FromBody] CreatePropertyDto createDto)
    {
        if (!ModelState.IsValid)
        {
            var errors = ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage)
                .ToList();
            return BadRequest(ApiResponse<PropertyDto>.ErrorResult("Invalid input data", errors));
        }

        var result = await _propertyService.CreatePropertyAsync(createDto);
        return result.Success ? CreatedAtAction(nameof(GetPropertyById), new { id = result.Data?.Id }, result) : BadRequest(result);
    }

    /// <summary>
    /// Updates an existing property
    /// </summary>
    [HttpPut("{id}")]
    public async Task<ActionResult<ApiResponse<PropertyDto?>>> UpdateProperty(string id, [FromBody] UpdatePropertyDto updateDto)
    {
        if (!ModelState.IsValid)
        {
            var errors = ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage)
                .ToList();
            return BadRequest(ApiResponse<PropertyDto?>.ErrorResult("Invalid input data", errors));
        }

        var result = await _propertyService.UpdatePropertyAsync(id, updateDto);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Deletes a property
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<ActionResult<ApiResponse<bool>>> DeleteProperty(string id)
    {
        var result = await _propertyService.DeletePropertyAsync(id);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Gets property traces
    /// </summary>
    [HttpGet("{id}/traces")]
    public async Task<ActionResult<ApiResponse<IEnumerable<PropertyTraceDto>>>> GetPropertyTraces(string id)
    {
        var result = await _propertyService.GetPropertyTracesAsync(id);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Gets property images
    /// </summary>
    [HttpGet("{id}/images")]
    public async Task<ActionResult<ApiResponse<IEnumerable<PropertyImageDto>>>> GetPropertyImages(string id)
    {
        var result = await _propertyService.GetPropertyImagesAsync(id);
        return result.Success ? Ok(result) : BadRequest(result);
    }
}
