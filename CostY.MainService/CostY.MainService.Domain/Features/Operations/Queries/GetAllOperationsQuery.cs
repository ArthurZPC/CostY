using CostY.MainService.Domain.DTOs;
using MediatR;

namespace CostY.MainService.Domain.Features.Operations.Queries
{
    public record GetAllOperationsQuery() : IRequest<IEnumerable<OperationDto>>;
}
