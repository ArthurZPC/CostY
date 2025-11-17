using MediatR;

namespace CostY.MainService.Domain.Features.Operations.Commands
{
    public record UpdateOperationCommand(Guid Id, decimal? Amount, int? AccountId, int? CategoryId) : IRequest;
}
