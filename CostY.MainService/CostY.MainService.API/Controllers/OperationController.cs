using CostY.MainService.Database.Entities.Enums;
using CostY.MainService.Domain.Features.Operations.Commands;
using CostY.MainService.Domain.Features.Operations.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace CostY.MainService.API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class OperationController : ControllerBase
    {
        private readonly IMediator _mediator;

        public OperationController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("{id:guid}", Name = "GetOperationById")]
        public async Task<IActionResult> GetOperationById(Guid id)
        {
            var result = await _mediator.Send(new GetOperationByIdQuery(id));
            return result is null ? NotFound() : Ok(result);
        }

        [HttpGet("GetAllOperations")]
        public async Task<IActionResult> GetAllOperations()
        {
            var result = await _mediator.Send(new GetAllOperationsQuery());
            return Ok(result);
        }

        [HttpGet("GetAllOperationsPaged")]
        public async Task<IActionResult> GetAllOperationsPaged([FromQuery] int? pageSize, [FromQuery] int? offset)
        {
            var result = await _mediator.Send(new GetAllOperationsPagedQuery(pageSize ?? 10, offset ?? 0));
            return Ok(result);
        }

        [HttpGet("GetOperationsByAccount/{id:int}")]
        public async Task<IActionResult> GetOperationsByAccount(int id)
        {
            var result = await _mediator.Send(new GetOperationsByAccountQuery(id));
            return Ok(result);
        }

        [HttpGet("GetOperationsByCategory/{id:int}")]
        public async Task<IActionResult> GetOperationsByCategory(int id)
        {
            var result = await _mediator.Send(new GetOperationsByCategoryQuery(id));
            return Ok(result);
        }

        [HttpGet("GetOperationsByCategoryType/{type:int}")]
        public async Task<IActionResult> GetOperationsByCategoryType(int type)
        {
            var result = await _mediator.Send(new GetOperationsByCategoryTypeQuery((CategoryType)type));
            return Ok(result);
        }

        [HttpPost("Create")]
        public async Task<IActionResult> CreateOperation([FromBody] CreateOperationCommand command)
        {
            var result = await _mediator.Send(command);
            return Ok(result);
        }

        [HttpPatch("Update")]
        public async Task<IActionResult> UpdateOperation([FromBody] UpdateOperationCommand command)
        {
            await _mediator.Send(command);
            return NoContent();
        }

        [HttpDelete("Delete/{id:guid}")]
        public async Task<IActionResult> DeleteOperation(Guid id)
        {
            var result = await _mediator.Send(new DeleteOperationCommand(id));
            return result is null ? NotFound() : NoContent();
        }
    }
}
