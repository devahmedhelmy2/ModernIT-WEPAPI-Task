using Ardalis.Result;
using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using ModernIT_WEPAPI_Task.Core.Entities;
using ModernIT_WEPAPI_Task.Core.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ModernIT_WEPAPI_Task.Core.MediatR.Applicants.Commands.CreateApplicant
{
    public class CreateApplicantCommandHandler : IRequestHandler<CreateApplicantCommand, Result<int>>
    {
        private readonly IModernItDBContext _context;
        private readonly IMapper _mapper;
        private readonly ILogger<CreateApplicantCommandHandler> _logger;

        public CreateApplicantCommandHandler(IModernItDBContext context, IMapper mapper, ILogger<CreateApplicantCommandHandler> logger)
        {
            _context = context;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<Result<int>> Handle(CreateApplicantCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var applicant = _mapper.Map<Applicant>(request.CreateApplicantDto);

                _context.Applicants.Add(applicant);
                await _context.SaveChangesAsync();

                return Result<int>.Success(applicant.Id);
            }
            catch (Exception ex)
            {
                ex.Data.Add("Request", request);
                _logger.LogError(ex, "CreateEventCommand");
                return Result<int>.Error($"Error creating applicant: {ex.Message}");
            }
        }
    }
}
