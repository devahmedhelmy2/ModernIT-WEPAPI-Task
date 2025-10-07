using FluentValidation;
using ModernIT_WEPAPI_Task.Core.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ModernIT_WEPAPI_Task.Core.MediatR.Applicants.Commands.CreateApplicant
{
    public class CreateApplicantCommandValidator : AbstractValidator<CreateApplicantCommand>
    {
        private readonly ICountryValidationService _countryValidationService;

        public CreateApplicantCommandValidator(ICountryValidationService countryValidationService)
        {
            _countryValidationService = countryValidationService;

            RuleFor(x => x.CreateApplicantDto.Name)
                .NotEmpty().WithMessage("Name is required")
                .MinimumLength(5).WithMessage("Name must be at least 5 characters");

            RuleFor(x => x.CreateApplicantDto.FamilyName)
                .NotEmpty().WithMessage("Family name is required")
                .MinimumLength(5).WithMessage("Family name must be at least 5 characters");

            RuleFor(x => x.CreateApplicantDto.Address)
                .NotEmpty().WithMessage("Address is required")
                .MinimumLength(10).WithMessage("Address must be at least 10 characters");

            RuleFor(x => x.CreateApplicantDto.CountryOfOrigin)
                .NotEmpty().WithMessage("Country of origin is required")
                .MustAsync(BeValidCountry).WithMessage("Country must be a valid country");

            RuleFor(x => x.CreateApplicantDto.EmailAddress)
                .NotEmpty().WithMessage("Email is required")
                .EmailAddress().WithMessage("Valid email is required")
                .Must(BeValidEmailDomain).WithMessage("Email must have valid domain");

            RuleFor(x => x.CreateApplicantDto.Age)
                .InclusiveBetween(20, 60).WithMessage("Age must be between 20 and 60");
        }

        private async Task<bool> BeValidCountry(string country, CancellationToken cancellationToken)
        {
            return await _countryValidationService.IsValidCountryAsync(country);
        }

        private bool BeValidEmailDomain(string email)
        {
            return email.Contains("@") && email.Contains(".") &&
                   email.Split('.').Last().Length >= 2;
        }
    }
}
