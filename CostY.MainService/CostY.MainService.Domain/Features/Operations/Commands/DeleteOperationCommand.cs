using MediatR;

namespace CostY.MainService.Domain.Features.Operations.Commands
{
    public record DeleteOperationCommand(Guid Id) : IRequest<Guid?>;
}
