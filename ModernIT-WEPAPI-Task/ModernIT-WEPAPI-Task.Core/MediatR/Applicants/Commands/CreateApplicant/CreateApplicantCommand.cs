using Ardalis.Result;
using MediatR;
using ModernIT_WEPAPI_Task.Core.MediatR.Applicants.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ModernIT_WEPAPI_Task.Core.MediatR.Applicants.Commands.CreateApplicant
{
    public class CreateApplicantCommand : IRequest<Result<int>>
    {
        public CreateApplicantDto CreateApplicantDto { get; set; } = new();
    }
}
