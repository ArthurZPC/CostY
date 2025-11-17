using MediatR;

namespace CostY.MainService.Domain.Features.Accounts.Commands
{
    public record DeleteAccountCommand(int Id) : IRequest<int?>;
}
