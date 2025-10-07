using Ardalis.Result.AspNetCore;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using ModernIT_WEPAPI_Task.Core.MediatR.Applicants.Commands.CreateApplicant;
using ModernIT_WEPAPI_Task.Core.MediatR.Applicants.Commands.DeleteApplicant;
using ModernIT_WEPAPI_Task.Core.MediatR.Applicants.Commands.UpdateApplicant;
using ModernIT_WEPAPI_Task.Core.MediatR.Applicants.Models;
using ModernIT_WEPAPI_Task.Core.MediatR.Applicants.Queries.GetAllApplicants;
using ModernIT_WEPAPI_Task.Core.MediatR.Applicants.Queries.GetApplicantById;

namespace ModernIT_WEPAPI_Task.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ApplicantsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public ApplicantsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<ActionResult<List<ApplicantDto>>> GetAll()
        {
            var result = await _mediator.Send(new GetAllApplicantsQuery());
            return this.ToActionResult(result);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ApplicantDto>> GetById(int id)
        {
            var result = await _mediator.Send(new GetApplicantByIdQuery { Id = id });
            return this.ToActionResult(result);
        }

        [HttpPost]
        public async Task<ActionResult<int>> Create([FromBody] CreateApplicantDto createDto)
        {
            var result = await _mediator.Send(new CreateApplicantCommand
            {
                CreateApplicantDto = createDto
            });
            return this.ToActionResult(result);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> Update(int id, [FromBody] UpdateApplicantDto updateDto)
        {
            var result = await _mediator.Send(new UpdateApplicantCommand
            {
                Id = id,
                UpdateApplicantDto = updateDto
            });
            return this.ToActionResult(result);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            var result = await _mediator.Send(new DeleteApplicantCommand { Id = id });
            return this.ToActionResult(result);
        }
    }
}
