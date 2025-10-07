using Ardalis.Result;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using ModernIT_WEPAPI_Task.Core.Interface;
using ModernIT_WEPAPI_Task.Core.MediatR.Applicants.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ModernIT_WEPAPI_Task.Core.MediatR.Applicants.Queries.GetApplicantById
{
    public class GetApplicantByIdQueryHandler : IRequestHandler<GetApplicantByIdQuery, Result<ApplicantDto>>
    {
        private readonly IModernItDBContext _context;
        private readonly IMapper _mapper;

        public GetApplicantByIdQueryHandler(IModernItDBContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<Result<ApplicantDto>> Handle(GetApplicantByIdQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var applicant = await _context.Applicants
                    .AsNoTracking()
                    .ProjectTo<ApplicantDto>(_mapper.ConfigurationProvider)
                    .FirstOrDefaultAsync(a => a.Id == request.Id, cancellationToken);

                if (applicant == null)
                {
                    return Result<ApplicantDto>.NotFound($"Applicant with ID {request.Id} not found");
                }

                return Result<ApplicantDto>.Success(applicant);
            }
            catch (Exception ex)
            {
                return Result<ApplicantDto>.Error($"Error retrieving applicant: {ex.Message}");
            }
        }
    }
}
