using Ardalis.Result;
using MediatR;
using Microsoft.EntityFrameworkCore;
using ModernIT_WEPAPI_Task.Core.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ModernIT_WEPAPI_Task.Core.MediatR.Applicants.Commands.DeleteApplicant
{
    public class DeleteApplicantCommandHandler : IRequestHandler<DeleteApplicantCommand, Result>
    {
        private readonly IModernItDBContext _context;

        public DeleteApplicantCommandHandler(IModernItDBContext context)
        {
            _context = context;
        }

        public async Task<Result> Handle(DeleteApplicantCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var applicant = await _context.Applicants
                    .FirstOrDefaultAsync(a => a.Id == request.Id, cancellationToken);

                if (applicant == null)
                {
                    return Result.NotFound($"Applicant with ID {request.Id} not found");
                }

                _context.Applicants.Remove(applicant);
                await _context.SaveChangesAsync();

                return Result.Success();
            }
            catch (Exception ex)
            {
                return Result.Error($"Error deleting applicant: {ex.Message}");
            }
        }
    }
}
