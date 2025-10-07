using Ardalis.Result;
using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using ModernIT_WEPAPI_Task.Core.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ModernIT_WEPAPI_Task.Core.MediatR.Applicants.Commands.UpdateApplicant
{
    public class UpdateApplicantCommandHandler : IRequestHandler<UpdateApplicantCommand, Result>
    {
        private readonly IModernItDBContext _context;
        private readonly IMapper _mapper;

        public UpdateApplicantCommandHandler(IModernItDBContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<Result> Handle(UpdateApplicantCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var applicant = await _context.Applicants
                    .FirstOrDefaultAsync(a => a.Id == request.Id, cancellationToken);

                if (applicant == null)
                {
                    return Result.NotFound($"Applicant with ID {request.Id} not found");
                }

                _mapper.Map(request.UpdateApplicantDto, applicant);

                await _context.SaveChangesAsync();

                return Result.Success();
            }
            catch (Exception ex)
            {
                return Result.Error($"Error updating applicant: {ex.Message}");
            }
        }
    }
}
