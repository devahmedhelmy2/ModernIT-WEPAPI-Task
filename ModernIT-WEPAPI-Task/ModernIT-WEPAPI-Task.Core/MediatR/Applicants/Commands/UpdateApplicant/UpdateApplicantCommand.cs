using Ardalis.Result;
using MediatR;
using ModernIT_WEPAPI_Task.Core.MediatR.Applicants.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ModernIT_WEPAPI_Task.Core.MediatR.Applicants.Commands.UpdateApplicant
{
    public class UpdateApplicantCommand : IRequest<Result>
    {
        public int Id { get; set; }
        public UpdateApplicantDto UpdateApplicantDto { get; set; } = new();
    }
}
