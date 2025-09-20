using FluentValidation;
using PropertyAPI.Application.DTOs;

namespace PropertyAPI.Application.Validators;

public class UpdateOwnerDtoValidator : AbstractValidator<UpdateOwnerDto>
{
    public UpdateOwnerDtoValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Owner name is required")
            .MaximumLength(100).WithMessage("Name cannot exceed 100 characters");

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email is required")
            .EmailAddress().WithMessage("Email is not valid")
            .MaximumLength(100).WithMessage("Email cannot exceed 100 characters");

        RuleFor(x => x.Phone)
            .NotEmpty().WithMessage("Phone is required")
            .Matches(@"^\+?[1-9]\d{1,14}$").WithMessage("Phone is not valid")
            .MaximumLength(20).WithMessage("Phone cannot exceed 20 characters");
    }
}

