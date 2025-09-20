using PropertyAPI.Application.DTOs;

namespace PropertyAPI.Application.Services;

public interface IPropertyService
{
    Task<ApiResponse<IEnumerable<PropertyDto>>> GetAllPropertiesAsync();
    Task<ApiResponse<PropertyDto?>> GetPropertyByIdAsync(string id);
    Task<ApiResponse<IEnumerable<PropertyDto>>> GetPropertiesByOwnerAsync(string ownerId);
    Task<ApiResponse<IEnumerable<PropertyDto>>> SearchPropertiesAsync(PropertySearchDto searchDto);
    Task<ApiResponse<PropertyDto>> CreatePropertyAsync(CreatePropertyDto createDto);
    Task<ApiResponse<PropertyDto?>> UpdatePropertyAsync(string id, UpdatePropertyDto updateDto);
    Task<ApiResponse<bool>> DeletePropertyAsync(string id);
    Task<ApiResponse<IEnumerable<PropertyTraceDto>>> GetPropertyTracesAsync(string id);
    Task<ApiResponse<IEnumerable<PropertyImageDto>>> GetPropertyImagesAsync(string id);
}

