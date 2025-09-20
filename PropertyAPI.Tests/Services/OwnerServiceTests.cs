using AutoMapper;
using FluentAssertions;
using Moq;
using PropertyAPI.Application.DTOs;
using PropertyAPI.Application.Mappings;
using PropertyAPI.Application.Services;
using PropertyAPI.Domain.Entities;
using PropertyAPI.Domain.Interfaces;

namespace PropertyAPI.Tests.Services;

public class OwnerServiceTests
{
    private readonly Mock<IOwnerRepository> _ownerRepositoryMock;
    private readonly IMapper _mapper;
    private readonly OwnerService _ownerService;

    public OwnerServiceTests()
    {
        _ownerRepositoryMock = new Mock<IOwnerRepository>();
        
        var config = new MapperConfiguration(cfg => cfg.AddProfile<MappingProfile>());
        _mapper = config.CreateMapper();
        
        _ownerService = new OwnerService(_ownerRepositoryMock.Object, _mapper);
    }

    [Fact]
    public async Task GetAllOwnersAsync_ShouldReturnAllOwners_WhenOwnersExist()
    {
        // Arrange
        var owners = new List<Owner>
        {
            new() { Id = "1", Name = "Owner 1", Email = "owner1@test.com" },
            new() { Id = "2", Name = "Owner 2", Email = "owner2@test.com" }
        };

        _ownerRepositoryMock.Setup(x => x.GetAllAsync()).ReturnsAsync(owners);

        // Act
        var result = await _ownerService.GetAllOwnersAsync();

        // Assert
        result.Should().NotBeNull();
        result.Success.Should().BeTrue();
        result.Data.Should().HaveCount(2);
        result.Data!.First().Name.Should().Be("Owner 1");
        result.Data!.Last().Name.Should().Be("Owner 2");
    }

    [Fact]
    public async Task GetOwnerByIdAsync_ShouldReturnOwner_WhenOwnerExists()
    {
        // Arrange
        var owner = new Owner { Id = "1", Name = "Owner 1", Email = "owner1@test.com" };

        _ownerRepositoryMock.Setup(x => x.GetByIdAsync("1")).ReturnsAsync(owner);

        // Act
        var result = await _ownerService.GetOwnerByIdAsync("1");

        // Assert
        result.Should().NotBeNull();
        result.Success.Should().BeTrue();
        result.Data!.Name.Should().Be("Owner 1");
        result.Data!.Email.Should().Be("owner1@test.com");
    }

    [Fact]
    public async Task GetOwnerByIdAsync_ShouldReturnError_WhenOwnerDoesNotExist()
    {
        // Arrange
        _ownerRepositoryMock.Setup(x => x.GetByIdAsync("1")).ReturnsAsync((Owner?)null);

        // Act
        var result = await _ownerService.GetOwnerByIdAsync("1");

        // Assert
        result.Should().NotBeNull();
        result.Success.Should().BeFalse();
        result.Message.Should().Be("Owner not found");
    }

    [Fact]
    public async Task CreateOwnerAsync_ShouldCreateOwner_WhenValidData()
    {
        // Arrange
        var createDto = new CreateOwnerDto
        {
            Name = "Owner Nuevo",
            Email = "owner@test.com",
            Phone = "+1234567890"
        };

        var createdOwner = new Owner
        {
            Id = "1",
            Name = "Owner Nuevo",
            Email = "owner@test.com",
            Phone = "+1234567890"
        };

        _ownerRepositoryMock.Setup(x => x.CreateAsync(It.IsAny<Owner>())).ReturnsAsync(createdOwner);

        // Act
        var result = await _ownerService.CreateOwnerAsync(createDto);

        // Assert
        result.Should().NotBeNull();
        result.Success.Should().BeTrue();
        result.Data!.Name.Should().Be("Owner Nuevo");
        result.Message.Should().Be("Owner created successfully");
    }

    [Fact]
    public async Task UpdateOwnerAsync_ShouldUpdateOwner_WhenOwnerExists()
    {
        // Arrange
        var updateDto = new UpdateOwnerDto
        {
            Name = "Owner Actualizado",
            Email = "updated@test.com",
            Phone = "+1234567890"
        };

        var existingOwner = new Owner
        {
            Id = "1",
            Name = "Owner Original",
            Email = "original@test.com",
            Phone = "+1234567890"
        };

        var updatedOwner = new Owner
        {
            Id = "1",
            Name = "Owner Actualizado",
            Email = "updated@test.com",
            Phone = "+1234567890"
        };

        _ownerRepositoryMock.Setup(x => x.GetByIdAsync("1")).ReturnsAsync(existingOwner);
        _ownerRepositoryMock.Setup(x => x.UpdateAsync("1", It.IsAny<Owner>())).ReturnsAsync(updatedOwner);

        // Act
        var result = await _ownerService.UpdateOwnerAsync("1", updateDto);

        // Assert
        result.Should().NotBeNull();
        result.Success.Should().BeTrue();
        result.Data!.Name.Should().Be("Owner Actualizado");
        result.Message.Should().Be("Owner updated successfully");
    }

    [Fact]
    public async Task DeleteOwnerAsync_ShouldDeleteOwner_WhenOwnerExists()
    {
        // Arrange
        _ownerRepositoryMock.Setup(x => x.ExistsAsync("1")).ReturnsAsync(true);
        _ownerRepositoryMock.Setup(x => x.DeleteAsync("1")).ReturnsAsync(true);

        // Act
        var result = await _ownerService.DeleteOwnerAsync("1");

        // Assert
        result.Should().NotBeNull();
        result.Success.Should().BeTrue();
        result.Data.Should().BeTrue();
        result.Message.Should().Be("Owner deleted successfully");
    }
}

