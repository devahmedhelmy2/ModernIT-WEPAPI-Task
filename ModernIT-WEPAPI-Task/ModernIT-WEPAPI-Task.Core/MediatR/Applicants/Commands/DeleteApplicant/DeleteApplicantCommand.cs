using Ardalis.Result;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ModernIT_WEPAPI_Task.Core.MediatR.Applicants.Commands.DeleteApplicant
{
    public class DeleteApplicantCommand : IRequest<Result>
    {
        public int Id { get; set; }
    }
}
