using MediatR;

namespace CostY.MainService.Domain.Features.Accounts.Commands
{
    public record UpdateAccountCommand(int Id, string? Name, decimal? Balance) : IRequest;
}
