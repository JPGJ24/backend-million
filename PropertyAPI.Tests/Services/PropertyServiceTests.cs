using AutoMapper;
using FluentAssertions;
using Moq;
using PropertyAPI.Application.DTOs;
using PropertyAPI.Application.Mappings;
using PropertyAPI.Application.Services;
using PropertyAPI.Domain.Entities;
using PropertyAPI.Domain.Interfaces;

namespace PropertyAPI.Tests.Services;

public class PropertyServiceTests
{
    private readonly Mock<IPropertyRepository> _propertyRepositoryMock;
    private readonly Mock<IOwnerRepository> _ownerRepositoryMock;
    private readonly Mock<IPropertyTraceRepository> _propertyTraceRepositoryMock;
    private readonly Mock<IPropertyImageRepository> _propertyImageRepositoryMock;
    private readonly IMapper _mapper;
    private readonly PropertyService _propertyService;

    public PropertyServiceTests()
    {
        _propertyRepositoryMock = new Mock<IPropertyRepository>();
        _ownerRepositoryMock = new Mock<IOwnerRepository>();
        _propertyTraceRepositoryMock = new Mock<IPropertyTraceRepository>();
        _propertyImageRepositoryMock = new Mock<IPropertyImageRepository>();
        
        var config = new MapperConfiguration(cfg => cfg.AddProfile<MappingProfile>());
        _mapper = config.CreateMapper();
        
        _propertyService = new PropertyService(_propertyRepositoryMock.Object, _ownerRepositoryMock.Object, _propertyTraceRepositoryMock.Object, _propertyImageRepositoryMock.Object, _mapper);
    }

    [Fact]
    public async Task GetAllPropertiesAsync_ShouldReturnAllProperties_WhenPropertiesExist()
    {
        // Arrange
        var properties = new List<Property>
        {
            new() { Id = "1", Name = "Casa Test", IdOwner = "owner1" },
            new() { Id = "2", Name = "Apartamento Test", IdOwner = "owner2" }
        };

        var owners = new List<Owner>
        {
            new() { Id = "owner1", Name = "Owner 1" },
            new() { Id = "owner2", Name = "Owner 2" }
        };

        _propertyRepositoryMock.Setup(x => x.GetAllAsync()).ReturnsAsync(properties);
        _ownerRepositoryMock.Setup(x => x.GetByIdAsync("owner1")).ReturnsAsync(owners[0]);
        _ownerRepositoryMock.Setup(x => x.GetByIdAsync("owner2")).ReturnsAsync(owners[1]);

        // Act
        var result = await _propertyService.GetAllPropertiesAsync();

        // Assert
        result.Should().NotBeNull();
        result.Success.Should().BeTrue();
        result.Data.Should().HaveCount(2);
        result.Data!.First().Name.Should().Be("Casa Test");
        result.Data!.Last().Name.Should().Be("Apartamento Test");
    }

    [Fact]
    public async Task GetPropertyByIdAsync_ShouldReturnProperty_WhenPropertyExists()
    {
        // Arrange
        var property = new Property { Id = "1", Name = "Casa Test", IdOwner = "owner1" };
        var owner = new Owner { Id = "owner1", Name = "Owner 1" };

        _propertyRepositoryMock.Setup(x => x.GetByIdAsync("1")).ReturnsAsync(property);
        _ownerRepositoryMock.Setup(x => x.GetByIdAsync("owner1")).ReturnsAsync(owner);

        // Act
        var result = await _propertyService.GetPropertyByIdAsync("1");

        // Assert
        result.Should().NotBeNull();
        result.Success.Should().BeTrue();
        result.Data!.Name.Should().Be("Casa Test");
        result.Data!.Owner!.Name.Should().Be("Owner 1");
    }

    [Fact]
    public async Task GetPropertyByIdAsync_ShouldReturnError_WhenPropertyDoesNotExist()
    {
        // Arrange
        _propertyRepositoryMock.Setup(x => x.GetByIdAsync("1")).ReturnsAsync((Property?)null);

        // Act
        var result = await _propertyService.GetPropertyByIdAsync("1");

        // Assert
        result.Should().NotBeNull();
        result.Success.Should().BeFalse();
        result.Message.Should().Be("Property not found");
    }

    [Fact]
    public async Task CreatePropertyAsync_ShouldCreateProperty_WhenValidData()
    {
        // Arrange
        var createDto = new CreatePropertyDto
        {
            IdOwner = "owner1",
            Name = "Casa Nueva",
            Description = "Test description",
            Price = 100000,
            PriceType = "sale",
            Currency = "USD",
            Images = new List<string> { "https://example.com/image.jpg" },
            Location = new LocationDto
            {
                City = "Miami",
                Zone = "South Beach",
                Address = "Calle Test 123",
                Lat = 25.7907,
                Lng = -80.13
            },
            Details = new PropertyDetailsDto
            {
                Area = 150,
                Bedrooms = 3,
                Bathrooms = 2,
                Parking = 1
            },
            PropertyType = "apartment",
            Amenities = new List<string> { "pool", "gym" },
            Agent = new AgentDto
            {
                Name = "Juan Pérez",
                Email = "juan@example.com",
                Phone = "+1234567890",
                Rating = 4.5m,
                Properties = 10
            }
        };

        var owner = new Owner { Id = "owner1", Name = "Owner 1" };
        var createdProperty = new Property
        {
            Id = "1",
            IdOwner = "owner1",
            Name = "Casa Nueva",
            Description = "Test description",
            Price = 100000,
            PriceType = "sale",
            Currency = "USD",
            Images = new List<string> { "https://example.com/image.jpg" },
            Location = new Location
            {
                City = "Miami",
                Zone = "South Beach",
                Address = "Calle Test 123",
                Lat = 25.7907,
                Lng = -80.13
            },
            Details = new PropertyDetails
            {
                Area = 150,
                Bedrooms = 3,
                Bathrooms = 2,
                Parking = 1
            },
            PropertyType = "apartment",
            Amenities = new List<string> { "pool", "gym" },
            Agent = new Agent
            {
                Name = "Juan Pérez",
                Email = "juan@example.com",
                Phone = "+1234567890",
                Rating = 4.5m,
                Properties = 10
            }
        };

        _ownerRepositoryMock.Setup(x => x.ExistsAsync("owner1")).ReturnsAsync(true);
        _propertyRepositoryMock.Setup(x => x.CreateAsync(It.IsAny<Property>())).ReturnsAsync(createdProperty);
        _ownerRepositoryMock.Setup(x => x.GetByIdAsync("owner1")).ReturnsAsync(owner);

        // Act
        var result = await _propertyService.CreatePropertyAsync(createDto);

        // Assert
        result.Should().NotBeNull();
        result.Success.Should().BeTrue();
        result.Data!.Name.Should().Be("Casa Nueva");
        result.Message.Should().Be("Property created successfully");
    }

    [Fact]
    public async Task CreatePropertyAsync_ShouldReturnError_WhenOwnerDoesNotExist()
    {
        // Arrange
        var createDto = new CreatePropertyDto
        {
            IdOwner = "nonexistent",
            Name = "Casa Nueva",
            Description = "Test description",
            Price = 100000,
            PriceType = "sale",
            Currency = "USD",
            Images = new List<string> { "https://example.com/image.jpg" },
            Location = new LocationDto
            {
                City = "Miami",
                Zone = "South Beach",
                Address = "Calle Test 123",
                Lat = 25.7907,
                Lng = -80.13
            },
            Details = new PropertyDetailsDto
            {
                Area = 150,
                Bedrooms = 3,
                Bathrooms = 2,
                Parking = 1
            },
            PropertyType = "apartment",
            Amenities = new List<string> { "pool", "gym" },
            Agent = new AgentDto
            {
                Name = "Juan Pérez",
                Email = "juan@example.com",
                Phone = "+1234567890",
                Rating = 4.5m,
                Properties = 10
            }
        };

        _ownerRepositoryMock.Setup(x => x.ExistsAsync("nonexistent")).ReturnsAsync(false);

        // Act
        var result = await _propertyService.CreatePropertyAsync(createDto);

        // Assert
        result.Should().NotBeNull();
        result.Success.Should().BeFalse();
        result.Message.Should().Be("The specified owner does not exist");
    }

    [Fact]
    public async Task SearchPropertiesAsync_ShouldReturnFilteredProperties_WhenSearchCriteriaProvided()
    {
        // Arrange
        var searchDto = new PropertySearchDto
        {
            Name = "Casa",
            MinPrice = 50000,
            MaxPrice = 200000
        };

        var properties = new List<Property>
        {
            new() { Id = "1", Name = "Casa Test", Price = 100000, IdOwner = "owner1" }
        };

        var owner = new Owner { Id = "owner1", Name = "Owner 1" };

        _propertyRepositoryMock.Setup(x => x.SearchAdvancedAsync("Casa", null, null, 50000, 200000, null, null, null, null, null, null, null))
            .ReturnsAsync(properties);
        _ownerRepositoryMock.Setup(x => x.GetByIdAsync("owner1")).ReturnsAsync(owner);

        // Act
        var result = await _propertyService.SearchPropertiesAsync(searchDto);

        // Assert
        result.Should().NotBeNull();
        result.Success.Should().BeTrue();
        result.Data.Should().HaveCount(1);
        result.Data!.First().Name.Should().Be("Casa Test");
    }
}
