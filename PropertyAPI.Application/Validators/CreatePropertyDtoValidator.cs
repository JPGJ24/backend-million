using FluentValidation;
using PropertyAPI.Application.DTOs;

namespace PropertyAPI.Application.Validators;

public class CreatePropertyDtoValidator : AbstractValidator<CreatePropertyDto>
{
    public CreatePropertyDtoValidator()
    {
        RuleFor(x => x.IdOwner)
            .NotEmpty().WithMessage("Owner ID is required")
            .Length(24).WithMessage("Owner ID must be 24 characters");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Property name is required")
            .MaximumLength(100).WithMessage("Name cannot exceed 100 characters");

        RuleFor(x => x.Description)
            .NotEmpty().WithMessage("Description is required")
            .MaximumLength(1000).WithMessage("Description cannot exceed 1000 characters");

        RuleFor(x => x.Price)
            .GreaterThan(0).WithMessage("Price must be greater than 0")
            .LessThan(1000000000).WithMessage("Price cannot exceed 1,000,000,000");

        RuleFor(x => x.PriceType)
            .NotEmpty().WithMessage("Price type is required")
            .Must(BeValidPriceType).WithMessage("Invalid price type (must be 'sale' or 'rent')");

        RuleFor(x => x.Currency)
            .NotEmpty().WithMessage("Currency is required")
            .Length(3).WithMessage("Currency must be 3 characters (e.g: USD, EUR)");

        RuleFor(x => x.Images)
            .NotEmpty().WithMessage("At least one image must be provided")
            .Must(images => images.All(BeAValidUrl)).WithMessage("All image URLs must be valid");

        RuleFor(x => x.Location)
            .NotNull().WithMessage("Location is required");

        RuleFor(x => x.Location.City)
            .NotEmpty().WithMessage("City is required")
            .MaximumLength(50).WithMessage("City cannot exceed 50 characters");

        RuleFor(x => x.Location.Zone)
            .NotEmpty().WithMessage("Zone is required")
            .MaximumLength(50).WithMessage("Zone cannot exceed 50 characters");

        RuleFor(x => x.Location.Address)
            .NotEmpty().WithMessage("Address is required")
            .MaximumLength(200).WithMessage("Address cannot exceed 200 characters");

        RuleFor(x => x.Details)
            .NotNull().WithMessage("Property details are required");

        RuleFor(x => x.Details.Area)
            .GreaterThan(0).WithMessage("Area must be greater than 0")
            .LessThan(10000).WithMessage("Area cannot exceed 10,000 m²");

        RuleFor(x => x.Details.Bedrooms)
            .GreaterThanOrEqualTo(0).WithMessage("Number of bedrooms must be greater than or equal to 0")
            .LessThanOrEqualTo(20).WithMessage("Number of bedrooms cannot exceed 20");

        RuleFor(x => x.Details.Bathrooms)
            .GreaterThanOrEqualTo(0).WithMessage("Number of bathrooms must be greater than or equal to 0")
            .LessThanOrEqualTo(20).WithMessage("Number of bathrooms cannot exceed 20");

        RuleFor(x => x.Details.Parking)
            .GreaterThanOrEqualTo(0).WithMessage("Number of parking spaces must be greater than or equal to 0")
            .LessThanOrEqualTo(10).WithMessage("Number of parking spaces cannot exceed 10");

        RuleFor(x => x.PropertyType)
            .NotEmpty().WithMessage("Property type is required")
            .Must(BeValidPropertyType).WithMessage("Invalid property type");

        RuleFor(x => x.Agent)
            .NotNull().WithMessage("Agent information is required");

        RuleFor(x => x.Agent.Name)
            .NotEmpty().WithMessage("Agent name is required")
            .MaximumLength(100).WithMessage("Agent name cannot exceed 100 characters");

        RuleFor(x => x.Agent.Email)
            .NotEmpty().WithMessage("Agent email is required")
            .EmailAddress().WithMessage("Agent email is not valid");

        RuleFor(x => x.Agent.Phone)
            .NotEmpty().WithMessage("Agent phone is required")
            .MaximumLength(20).WithMessage("Agent phone cannot exceed 20 characters");

        RuleFor(x => x.Agent.Rating)
            .InclusiveBetween(0, 5).WithMessage("Agent rating must be between 0 and 5");

        RuleFor(x => x.Agent.Properties)
            .GreaterThanOrEqualTo(0).WithMessage("Agent properties count must be greater than or equal to 0");
    }

    private static bool BeAValidUrl(string url)
    {
        return Uri.TryCreate(url, UriKind.Absolute, out var result) &&
               (result.Scheme == Uri.UriSchemeHttp || result.Scheme == Uri.UriSchemeHttps);
    }

    private static bool BeValidPriceType(string priceType)
    {
        var validTypes = new[] { "sale", "rent" };
        return validTypes.Contains(priceType);
    }

    private static bool BeValidPropertyType(string propertyType)
    {
        var validTypes = new[] { "apartment", "house", "office", "commercial" };
        return validTypes.Contains(propertyType);
    }
}
