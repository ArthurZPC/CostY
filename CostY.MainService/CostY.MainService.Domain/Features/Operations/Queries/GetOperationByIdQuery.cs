using CostY.MainService.Domain.DTOs;
using MediatR;

namespace CostY.MainService.Domain.Features.Operations.Queries
{
    public record GetOperationByIdQuery(Guid Id) : IRequest<OperationDto>;
}
