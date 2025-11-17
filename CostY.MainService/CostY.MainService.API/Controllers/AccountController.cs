using CostY.MainService.Domain.Features.Accounts.Commands;
using CostY.MainService.Domain.Features.Accounts.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace CostY.MainService.API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class AccountController : ControllerBase
    {
        private readonly IMediator _mediator;

        public AccountController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("{id:int}", Name = "GetAccountById")]
        public async Task<IActionResult> GetAccountById(int id)
        {
            var result = await _mediator.Send(new GetAccountByIdQuery(id));
            return result is null ? NotFound() : Ok(result);
        }

        [HttpGet("GetAllAccounts")]
        public async Task<IActionResult> GetAllAccounts()
        {
            var result = await _mediator.Send(new GetAllAccountsQuery());
            return Ok(result);
        }

        [HttpPost("Create")]
        public async Task<IActionResult> CreateAccount([FromBody] CreateAccountCommand command)
        {
            var result = await _mediator.Send(command);
            return Ok(result);
        }

        [HttpPatch("Update")]
        public async Task<IActionResult> UpdateAccount([FromBody] UpdateAccountCommand command)
        {
            await _mediator.Send(command);
            return NoContent();
        }

        [HttpDelete("Delete/{id:int}")]
        public async Task<IActionResult> DeleteAccount(int id)
        {
            var result = await _mediator.Send(new DeleteAccountCommand(id));
            return result is null ? NotFound() : NoContent();
        }
    }
}
