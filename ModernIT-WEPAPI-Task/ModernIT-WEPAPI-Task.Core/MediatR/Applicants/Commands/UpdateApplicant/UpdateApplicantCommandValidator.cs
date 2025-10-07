using FluentValidation;
using ModernIT_WEPAPI_Task.Core.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ModernIT_WEPAPI_Task.Core.MediatR.Applicants.Commands.UpdateApplicant
{
    public class UpdateApplicantCommandValidator : AbstractValidator<UpdateApplicantCommand>
    {
        private readonly ICountryValidationService _countryValidationService;

        public UpdateApplicantCommandValidator(ICountryValidationService countryValidationService)
        {
            RuleFor(x => x.Id)
                .GreaterThan(0).WithMessage("Applicant ID must be greater than 0");

            RuleFor(x => x.UpdateApplicantDto.Name)
                .NotEmpty().WithMessage("Name is required")
                .MinimumLength(5).WithMessage("Name must be at least 5 characters");

            RuleFor(x => x.UpdateApplicantDto.FamilyName)
                .NotEmpty().WithMessage("Family name is required")
                .MinimumLength(5).WithMessage("Family name must be at least 5 characters");

            RuleFor(x => x.UpdateApplicantDto.Address)
                .NotEmpty().WithMessage("Address is required")
                .MinimumLength(10).WithMessage("Address must be at least 10 characters");

            RuleFor(x => x.UpdateApplicantDto.CountryOfOrigin)
                .NotEmpty().WithMessage("Country of origin is required")
                .MustAsync(BeValidCountry).WithMessage("Country must be a valid country");

            RuleFor(x => x.UpdateApplicantDto.EmailAddress)
                .NotEmpty().WithMessage("Email is required")
                .EmailAddress().WithMessage("Valid email is required")
                .Must(BeValidEmailDomain).WithMessage("Email must have valid domain");

            RuleFor(x => x.UpdateApplicantDto.Age)
                .InclusiveBetween(20, 60).WithMessage("Age must be between 20 and 60");
            _countryValidationService = countryValidationService;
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
