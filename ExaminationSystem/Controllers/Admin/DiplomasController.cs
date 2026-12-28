using ExaminationSystem.Common.Results;
using ExaminationSystem.DTOs.Diploma;
using ExaminationSystem.Features.DiplomaCatalog.Diplomas.Admin.Commands.CreateDiploma;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace ExaminationSystem.Controllers.Admin
{
    [Route("api/[controller]")]
    [ApiController]
    public class DiplomasController : ControllerBase
    {
        private readonly IMediator _mediator;

        public DiplomasController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        public async Task<ActionResult> Create(CreateDiplomaRequestDto requestDto)
        {
            var command = new CreateDiplomaCommand(requestDto.Title, requestDto.Description);

            var result = await _mediator.Send(command);

            var response = EndpointResponse.From(result, StatusCodes.Status201Created);

            return StatusCode(response.StatusCode, response);
        }
    }
}
