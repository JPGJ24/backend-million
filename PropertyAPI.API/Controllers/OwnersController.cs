using Microsoft.AspNetCore.Mvc;
using PropertyAPI.Application.DTOs;
using PropertyAPI.Application.Services;

namespace PropertyAPI.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OwnersController : ControllerBase
{
    private readonly IOwnerService _ownerService;

    public OwnersController(IOwnerService ownerService)
    {
        _ownerService = ownerService;
    }

    /// <summary>
    /// Gets all owners
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<ApiResponse<IEnumerable<OwnerDto>>>> GetAllOwners()
    {
        var result = await _ownerService.GetAllOwnersAsync();
        return result.Success ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Gets an owner by ID
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponse<OwnerDto?>>> GetOwnerById(string id)
    {
        var result = await _ownerService.GetOwnerByIdAsync(id);
        return result.Success ? Ok(result) : NotFound(result);
    }

    /// <summary>
    /// Creates a new owner
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<ApiResponse<OwnerDto>>> CreateOwner([FromBody] CreateOwnerDto createDto)
    {
        if (!ModelState.IsValid)
        {
            var errors = ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage)
                .ToList();
            return BadRequest(ApiResponse<OwnerDto>.ErrorResult("Invalid input data", errors));
        }

        var result = await _ownerService.CreateOwnerAsync(createDto);
        return result.Success ? CreatedAtAction(nameof(GetOwnerById), new { id = result.Data?.Id }, result) : BadRequest(result);
    }

    /// <summary>
    /// Updates an existing owner
    /// </summary>
    [HttpPut("{id}")]
    public async Task<ActionResult<ApiResponse<OwnerDto?>>> UpdateOwner(string id, [FromBody] UpdateOwnerDto updateDto)
    {
        if (!ModelState.IsValid)
        {
            var errors = ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage)
                .ToList();
            return BadRequest(ApiResponse<OwnerDto?>.ErrorResult("Invalid input data", errors));
        }

        var result = await _ownerService.UpdateOwnerAsync(id, updateDto);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Deletes an owner
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<ActionResult<ApiResponse<bool>>> DeleteOwner(string id)
    {
        var result = await _ownerService.DeleteOwnerAsync(id);
        return result.Success ? Ok(result) : BadRequest(result);
    }
}
