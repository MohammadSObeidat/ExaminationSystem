using ExaminationSystem.Common.Results;
using ExaminationSystem.DTOs.Diploma;
using ExaminationSystem.Features.DiplomaCatalog.Diplomas.Admin.Commands.CreateDiploma;
using ExaminationSystem.Features.DiplomaCatalog.Diplomas.Admin.Commands.DeleteDiploma;
using ExaminationSystem.Features.DiplomaCatalog.Diplomas.Admin.Commands.UpdateDiploma;
using ExaminationSystem.Features.DiplomaCatalog.Diplomas.Admin.Queries.GetAllDiplomas;
using ExaminationSystem.Features.DiplomaCatalog.Diplomas.Admin.Queries.GetDiplomaById;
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

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _mediator.Send(new GetAllDiplomasQuery());

            var response = EndpointResponse.From(result);

            return StatusCode(response.StatusCode, response);
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var result = await _mediator.Send(new GetDiplomaByIdQuery(id));

            var response = EndpointResponse.From(result);

            return StatusCode(response.StatusCode, response);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateDiplomaDto request)
        {
            var command = new CreateDiplomaCommand(request.Title, request.Description);

            var result = await _mediator.Send(command);

            var response = EndpointResponse.From(result, StatusCodes.Status201Created);

            return StatusCode(response.StatusCode, response);
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, UpdateDiplomaDto request)
        {
            var command = new UpdateDiplomaCommand(id, request.Title, request.Description);

            var result = await _mediator.Send(command);

            var response = EndpointResponse.From(result);

            return StatusCode(response.StatusCode, response);
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var command = new DeleteDiplomaCommand(id);

            var result = await _mediator.Send(command);

            var response = EndpointResponse.From(result);

            return StatusCode(response.StatusCode, response);
        }
    }
}
