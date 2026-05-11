using FluentValidation;

namespace Desafio.Application.Customers.Command.Create;

public sealed class CreateCustomerCommandValidator : AbstractValidator<CreateCustomerCommand>
{
    public CreateCustomerCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Name cannot be empty")
            .MaximumLength(255).WithMessage("Name cannot be longer than 255 characters");

        RuleFor(x => x.Birthdate)
            .NotEmpty().WithMessage("Birth date must be provided.")
            .Must(birth => birth < DateTime.Now).WithMessage("Birth date cannot be in the future.")
            .Must(birth => birth <= DateTime.Today.AddYears(-18)).WithMessage("Customer must be at least 18 years old");

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email cannot be empty")
            .Matches(@"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$").WithMessage("Invalid e-mail format");

        RuleFor(x => x.Cpf)
            .NotEmpty().WithMessage("Cpf cannot be empty")
            .Length(11).WithMessage("Cpf must have exactly 11 digits")
            .Matches(@"^\d{11}$").WithMessage("Cpf must contain only digits");
    }
}
