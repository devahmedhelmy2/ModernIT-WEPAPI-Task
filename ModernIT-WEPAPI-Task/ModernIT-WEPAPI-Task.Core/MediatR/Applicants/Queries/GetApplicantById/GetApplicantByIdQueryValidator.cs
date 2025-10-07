using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ModernIT_WEPAPI_Task.Core.MediatR.Applicants.Queries.GetApplicantById
{
    public class GetApplicantByIdQueryValidator : AbstractValidator<GetApplicantByIdQuery>
    {
        public GetApplicantByIdQueryValidator()
        {
            RuleFor(x => x.Id)
                .GreaterThan(0).WithMessage("Applicant ID must be greater than 0");
        }
    }
}
