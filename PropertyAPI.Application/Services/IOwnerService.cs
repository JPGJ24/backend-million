using PropertyAPI.Application.DTOs;

namespace PropertyAPI.Application.Services;

public interface IOwnerService
{
    Task<ApiResponse<IEnumerable<OwnerDto>>> GetAllOwnersAsync();
    Task<ApiResponse<OwnerDto?>> GetOwnerByIdAsync(string id);
    Task<ApiResponse<OwnerDto>> CreateOwnerAsync(CreateOwnerDto createDto);
    Task<ApiResponse<OwnerDto?>> UpdateOwnerAsync(string id, UpdateOwnerDto updateDto);
    Task<ApiResponse<bool>> DeleteOwnerAsync(string id);
}

