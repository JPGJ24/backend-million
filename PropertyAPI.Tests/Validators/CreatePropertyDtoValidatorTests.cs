using FluentAssertions;
using FluentValidation.TestHelper;
using PropertyAPI.Application.DTOs;
using PropertyAPI.Application.Validators;

namespace PropertyAPI.Tests.Validators;

public class CreatePropertyDtoValidatorTests
{
    private readonly CreatePropertyDtoValidator _validator;

    public CreatePropertyDtoValidatorTests()
    {
        _validator = new CreatePropertyDtoValidator();
    }

    [Fact]
    public void Should_Have_Error_When_IdOwner_Is_Empty()
    {
        // Arrange
        var dto = new CreatePropertyDto { IdOwner = string.Empty };

        // Act
        var result = _validator.TestValidate(dto);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.IdOwner)
            .WithErrorMessage("Owner ID is required");
    }

    [Fact]
    public void Should_Have_Error_When_IdOwner_Is_Not_24_Characters()
    {
        // Arrange
        var dto = new CreatePropertyDto { IdOwner = "123" };

        // Act
        var result = _validator.TestValidate(dto);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.IdOwner)
            .WithErrorMessage("Owner ID must be 24 characters");
    }

    [Fact]
    public void Should_Have_Error_When_Name_Is_Empty()
    {
        // Arrange
        var dto = new CreatePropertyDto { Name = string.Empty };

        // Act
        var result = _validator.TestValidate(dto);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Name)
            .WithErrorMessage("Property name is required");
    }

    [Fact]
    public void Should_Have_Error_When_Price_Is_Zero()
    {
        // Arrange
        var dto = new CreatePropertyDto { Price = 0 };

        // Act
        var result = _validator.TestValidate(dto);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Price)
            .WithErrorMessage("Price must be greater than 0");
    }

    [Fact]
    public void Should_Have_Error_When_Images_Are_Invalid()
    {
        // Arrange
        var dto = new CreatePropertyDto { Images = new List<string> { "invalid-url" } };

        // Act
        var result = _validator.TestValidate(dto);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Images)
            .WithErrorMessage("All image URLs must be valid");
    }

    [Fact]
    public void Should_Have_Error_When_PropertyType_Is_Invalid()
    {
        // Arrange
        var dto = new CreatePropertyDto { PropertyType = "InvalidType" };

        // Act
        var result = _validator.TestValidate(dto);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.PropertyType)
            .WithErrorMessage("Invalid property type");
    }

    [Fact]
    public void Should_Not_Have_Error_When_All_Fields_Are_Valid()
    {
        // Arrange
        var dto = new CreatePropertyDto
        {
            IdOwner = "507f1f77bcf86cd799439011",
            Name = "Casa Test",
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

        // Act
        var result = _validator.TestValidate(dto);

        // Assert
        result.ShouldNotHaveAnyValidationErrors();
    }
}
