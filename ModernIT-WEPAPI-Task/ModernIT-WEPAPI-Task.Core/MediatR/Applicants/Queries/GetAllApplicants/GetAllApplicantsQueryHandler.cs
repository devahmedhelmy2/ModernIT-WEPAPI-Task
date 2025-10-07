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

namespace ModernIT_WEPAPI_Task.Core.MediatR.Applicants.Queries.GetAllApplicants
{
    public class GetAllApplicantsQueryHandler : IRequestHandler<GetAllApplicantsQuery, Result<List<ApplicantDto>>>
    {
        private readonly IModernItDBContext _context;
        private readonly IMapper _mapper;

        public GetAllApplicantsQueryHandler(IModernItDBContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<Result<List<ApplicantDto>>> Handle(GetAllApplicantsQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var applicants = await _context.Applicants
                    .AsNoTracking()
                    .ProjectTo<ApplicantDto>(_mapper.ConfigurationProvider)
                    .ToListAsync(cancellationToken);

                return Result<List<ApplicantDto>>.Success(applicants);
            }
            catch (Exception ex)
            {
                return Result<List<ApplicantDto>>.Error($"Error retrieving applicants: {ex.Message}");
            }
        }
    }
}
