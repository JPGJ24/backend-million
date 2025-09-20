using AutoMapper;
using PropertyAPI.Application.DTOs;
using PropertyAPI.Application.Services;
using PropertyAPI.Domain.Entities;
using PropertyAPI.Domain.Interfaces;

namespace PropertyAPI.Application.Services;

public class OwnerService : IOwnerService
{
    private readonly IOwnerRepository _ownerRepository;
    private readonly IMapper _mapper;

    public OwnerService(IOwnerRepository ownerRepository, IMapper mapper)
    {
        _ownerRepository = ownerRepository;
        _mapper = mapper;
    }

    public async Task<ApiResponse<IEnumerable<OwnerDto>>> GetAllOwnersAsync()
    {
        try
        {
            var owners = await _ownerRepository.GetAllAsync();
            var ownerDtos = _mapper.Map<IEnumerable<OwnerDto>>(owners);
            return ApiResponse<IEnumerable<OwnerDto>>.SuccessResult(ownerDtos);
        }
        catch (Exception ex)
        {
            return ApiResponse<IEnumerable<OwnerDto>>.ErrorResult($"Error getting owners: {ex.Message}");
        }
    }

    public async Task<ApiResponse<OwnerDto?>> GetOwnerByIdAsync(string id)
    {
        try
        {
            if (string.IsNullOrEmpty(id))
            {
                return ApiResponse<OwnerDto?>.ErrorResult("Owner ID is required");
            }

            var owner = await _ownerRepository.GetByIdAsync(id);
            if (owner == null)
            {
                return ApiResponse<OwnerDto?>.ErrorResult("Owner not found");
            }

            var ownerDto = _mapper.Map<OwnerDto>(owner);
            return ApiResponse<OwnerDto?>.SuccessResult(ownerDto);
        }
        catch (Exception ex)
        {
            return ApiResponse<OwnerDto?>.ErrorResult($"Error getting owner: {ex.Message}");
        }
    }

    public async Task<ApiResponse<OwnerDto>> CreateOwnerAsync(CreateOwnerDto createDto)
    {
        try
        {
            var owner = _mapper.Map<Owner>(createDto);
            var createdOwner = await _ownerRepository.CreateAsync(owner);
            var ownerDto = _mapper.Map<OwnerDto>(createdOwner);
            return ApiResponse<OwnerDto>.SuccessResult(ownerDto, "Owner created successfully");
        }
        catch (Exception ex)
        {
            return ApiResponse<OwnerDto>.ErrorResult($"Error creating owner: {ex.Message}");
        }
    }

    public async Task<ApiResponse<OwnerDto?>> UpdateOwnerAsync(string id, UpdateOwnerDto updateDto)
    {
        try
        {
            if (string.IsNullOrEmpty(id))
            {
                return ApiResponse<OwnerDto?>.ErrorResult("Owner ID is required");
            }

            var existingOwner = await _ownerRepository.GetByIdAsync(id);
            if (existingOwner == null)
            {
                return ApiResponse<OwnerDto?>.ErrorResult("Owner not found");
            }

            _mapper.Map(updateDto, existingOwner);
            var updatedOwner = await _ownerRepository.UpdateAsync(id, existingOwner);
            
            if (updatedOwner == null)
            {
                return ApiResponse<OwnerDto?>.ErrorResult("Error updating owner");
            }

            var ownerDto = _mapper.Map<OwnerDto>(updatedOwner);
            return ApiResponse<OwnerDto?>.SuccessResult(ownerDto, "Owner updated successfully");
        }
        catch (Exception ex)
        {
            return ApiResponse<OwnerDto?>.ErrorResult($"Error updating owner: {ex.Message}");
        }
    }

    public async Task<ApiResponse<bool>> DeleteOwnerAsync(string id)
    {
        try
        {
            if (string.IsNullOrEmpty(id))
            {
                return ApiResponse<bool>.ErrorResult("Owner ID is required");
            }

            var exists = await _ownerRepository.ExistsAsync(id);
            if (!exists)
            {
                return ApiResponse<bool>.ErrorResult("Owner not found");
            }

            var deleted = await _ownerRepository.DeleteAsync(id);
            if (!deleted)
            {
                return ApiResponse<bool>.ErrorResult("Error deleting owner");
            }

            return ApiResponse<bool>.SuccessResult(true, "Owner deleted successfully");
        }
        catch (Exception ex)
        {
            return ApiResponse<bool>.ErrorResult($"Error deleting owner: {ex.Message}");
        }
    }
}

