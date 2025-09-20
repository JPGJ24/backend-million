using AutoMapper;
using PropertyAPI.Application.DTOs;
using PropertyAPI.Application.Services;
using PropertyAPI.Domain.Entities;
using PropertyAPI.Domain.Interfaces;

namespace PropertyAPI.Application.Services;

public class PropertyService : IPropertyService
{
    private readonly IPropertyRepository _propertyRepository;
    private readonly IOwnerRepository _ownerRepository;
    private readonly IPropertyTraceRepository _propertyTraceRepository;
    private readonly IPropertyImageRepository _propertyImageRepository;
    private readonly IMapper _mapper;

    public PropertyService(
        IPropertyRepository propertyRepository,
        IOwnerRepository ownerRepository,
        IPropertyTraceRepository propertyTraceRepository,
        IPropertyImageRepository propertyImageRepository,
        IMapper mapper)
    {
        _propertyRepository = propertyRepository;
        _ownerRepository = ownerRepository;
        _propertyTraceRepository = propertyTraceRepository;
        _propertyImageRepository = propertyImageRepository;
        _mapper = mapper;
    }

    public async Task<ApiResponse<IEnumerable<PropertyDto>>> GetAllPropertiesAsync()
    {
        try
        {
            var properties = await _propertyRepository.GetAllAsync();
            var propertyDtos = _mapper.Map<IEnumerable<PropertyDto>>(properties);
            
            // Load owner information for each property
            foreach (var propertyDto in propertyDtos)
            {
                var owner = await _ownerRepository.GetByIdAsync(propertyDto.IdOwner);
                propertyDto.Owner = _mapper.Map<OwnerDto>(owner);
            }

            return ApiResponse<IEnumerable<PropertyDto>>.SuccessResult(propertyDtos);
        }
        catch (Exception ex)
        {
            return ApiResponse<IEnumerable<PropertyDto>>.ErrorResult($"Error getting properties: {ex.Message}");
        }
    }

    public async Task<ApiResponse<PropertyDto?>> GetPropertyByIdAsync(string id)
    {
        try
        {
            if (string.IsNullOrEmpty(id))
            {
                return ApiResponse<PropertyDto?>.ErrorResult("Property ID is required");
            }

            var property = await _propertyRepository.GetByIdAsync(id);
            if (property == null)
            {
                return ApiResponse<PropertyDto?>.ErrorResult("Property not found");
            }

            var propertyDto = _mapper.Map<PropertyDto>(property);
            
            // Load owner information
            var owner = await _ownerRepository.GetByIdAsync(property.IdOwner);
            propertyDto.Owner = _mapper.Map<OwnerDto>(owner);

            return ApiResponse<PropertyDto?>.SuccessResult(propertyDto);
        }
        catch (Exception ex)
        {
            return ApiResponse<PropertyDto?>.ErrorResult($"Error getting property: {ex.Message}");
        }
    }

    public async Task<ApiResponse<IEnumerable<PropertyDto>>> GetPropertiesByOwnerAsync(string ownerId)
    {
        try
        {
            if (string.IsNullOrEmpty(ownerId))
            {
                return ApiResponse<IEnumerable<PropertyDto>>.ErrorResult("Owner ID is required");
            }

            var properties = await _propertyRepository.GetByOwnerIdAsync(ownerId);
            var propertyDtos = _mapper.Map<IEnumerable<PropertyDto>>(properties);
            
            // Load owner information for each property
            var owner = await _ownerRepository.GetByIdAsync(ownerId);
            var ownerDto = _mapper.Map<OwnerDto>(owner);
            
            foreach (var propertyDto in propertyDtos)
            {
                propertyDto.Owner = ownerDto;
            }

            return ApiResponse<IEnumerable<PropertyDto>>.SuccessResult(propertyDtos);
        }
        catch (Exception ex)
        {
            return ApiResponse<IEnumerable<PropertyDto>>.ErrorResult($"Error getting owner properties: {ex.Message}");
        }
    }

    public async Task<ApiResponse<IEnumerable<PropertyDto>>> SearchPropertiesAsync(PropertySearchDto searchDto)
    {
        try
        {
            var properties = await _propertyRepository.SearchAdvancedAsync(
                searchDto.Name,
                searchDto.City,
                searchDto.Zone,
                searchDto.MinPrice,
                searchDto.MaxPrice,
                searchDto.PriceType,
                searchDto.PropertyType,
                searchDto.MinBedrooms,
                searchDto.MinBathrooms,
                searchDto.MinArea,
                searchDto.Featured,
                searchDto.Amenities);

            var propertyDtos = _mapper.Map<IEnumerable<PropertyDto>>(properties);
            
            // Load owner information for each property
            foreach (var propertyDto in propertyDtos)
            {
                var owner = await _ownerRepository.GetByIdAsync(propertyDto.IdOwner);
                propertyDto.Owner = _mapper.Map<OwnerDto>(owner);
            }

            return ApiResponse<IEnumerable<PropertyDto>>.SuccessResult(propertyDtos);
        }
        catch (Exception ex)
        {
            return ApiResponse<IEnumerable<PropertyDto>>.ErrorResult($"Error searching properties: {ex.Message}");
        }
    }

    public async Task<ApiResponse<PropertyDto>> CreatePropertyAsync(CreatePropertyDto createDto)
    {
        try
        {
            // Validate owner exists
            var ownerExists = await _ownerRepository.ExistsAsync(createDto.IdOwner);
            if (!ownerExists)
            {
                return ApiResponse<PropertyDto>.ErrorResult("The specified owner does not exist");
            }

            var property = _mapper.Map<Property>(createDto);
            var createdProperty = await _propertyRepository.CreateAsync(property);
            var propertyDto = _mapper.Map<PropertyDto>(createdProperty);
            
            // Load owner information
            var owner = await _ownerRepository.GetByIdAsync(createdProperty.IdOwner);
            propertyDto.Owner = _mapper.Map<OwnerDto>(owner);

            return ApiResponse<PropertyDto>.SuccessResult(propertyDto, "Property created successfully");
        }
        catch (Exception ex)
        {
            return ApiResponse<PropertyDto>.ErrorResult($"Error creating property: {ex.Message}");
        }
    }

    public async Task<ApiResponse<PropertyDto?>> UpdatePropertyAsync(string id, UpdatePropertyDto updateDto)
    {
        try
        {
            if (string.IsNullOrEmpty(id))
            {
                return ApiResponse<PropertyDto?>.ErrorResult("Property ID is required");
            }

            var existingProperty = await _propertyRepository.GetByIdAsync(id);
            if (existingProperty == null)
            {
                return ApiResponse<PropertyDto?>.ErrorResult("Property not found");
            }

            _mapper.Map(updateDto, existingProperty);
            var updatedProperty = await _propertyRepository.UpdateAsync(id, existingProperty);
            
            if (updatedProperty == null)
            {
                return ApiResponse<PropertyDto?>.ErrorResult("Error updating property");
            }

            var propertyDto = _mapper.Map<PropertyDto>(updatedProperty);
            
            // Load owner information
            var owner = await _ownerRepository.GetByIdAsync(updatedProperty.IdOwner);
            propertyDto.Owner = _mapper.Map<OwnerDto>(owner);

            return ApiResponse<PropertyDto?>.SuccessResult(propertyDto, "Property updated successfully");
        }
        catch (Exception ex)
        {
            return ApiResponse<PropertyDto?>.ErrorResult($"Error updating property: {ex.Message}");
        }
    }

    public async Task<ApiResponse<bool>> DeletePropertyAsync(string id)
    {
        try
        {
            if (string.IsNullOrEmpty(id))
            {
                return ApiResponse<bool>.ErrorResult("Property ID is required");
            }

            var exists = await _propertyRepository.ExistsAsync(id);
            if (!exists)
            {
                return ApiResponse<bool>.ErrorResult("Property not found");
            }

            var deleted = await _propertyRepository.DeleteAsync(id);
            if (!deleted)
            {
                return ApiResponse<bool>.ErrorResult("Error deleting property");
            }

            return ApiResponse<bool>.SuccessResult(true, "Property deleted successfully");
        }
        catch (Exception ex)
        {
            return ApiResponse<bool>.ErrorResult($"Error deleting property: {ex.Message}");
        }
    }

    public async Task<ApiResponse<IEnumerable<PropertyTraceDto>>> GetPropertyTracesAsync(string id)
    {
        try
        {
            if (string.IsNullOrEmpty(id))
            {
                return ApiResponse<IEnumerable<PropertyTraceDto>>.ErrorResult("Property ID is required");
            }

            var traces = await _propertyTraceRepository.GetByPropertyIdAsync(id);
            var traceDtos = _mapper.Map<IEnumerable<PropertyTraceDto>>(traces);

            return ApiResponse<IEnumerable<PropertyTraceDto>>.SuccessResult(traceDtos, "Traces retrieved successfully");
        }
        catch (Exception ex)
        {
            return ApiResponse<IEnumerable<PropertyTraceDto>>.ErrorResult($"Error getting traces: {ex.Message}");
        }
    }

    public async Task<ApiResponse<IEnumerable<PropertyImageDto>>> GetPropertyImagesAsync(string id)
    {
        try
        {
            if (string.IsNullOrEmpty(id))
            {
                return ApiResponse<IEnumerable<PropertyImageDto>>.ErrorResult("Property ID is required");
            }

            var images = await _propertyImageRepository.GetByPropertyIdAsync(id);
            var imageDtos = _mapper.Map<IEnumerable<PropertyImageDto>>(images);

            return ApiResponse<IEnumerable<PropertyImageDto>>.SuccessResult(imageDtos, "Images retrieved successfully");
        }
        catch (Exception ex)
        {
            return ApiResponse<IEnumerable<PropertyImageDto>>.ErrorResult($"Error getting images: {ex.Message}");
        }
    }
}
