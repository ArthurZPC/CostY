using MediatR;

namespace CostY.MainService.Domain.Features.Accounts.Commands
{
    public record CreateAccountCommand(string Name, decimal Balance) : IRequest<int>;
}
