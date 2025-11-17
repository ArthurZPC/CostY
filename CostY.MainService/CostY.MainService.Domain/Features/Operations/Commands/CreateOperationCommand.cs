using MediatR;

namespace CostY.MainService.Domain.Features.Operations.Commands
{
    public record CreateOperationCommand(decimal Amount, int AccountId, int CategoryId) : IRequest<Guid>;
}
