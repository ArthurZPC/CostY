using CostY.MainService.Domain.DTOs;
using MediatR;

namespace CostY.MainService.Domain.Features.Operations.Queries
{
    public record GetOperationsByCategoryQuery(int CategoryId) : IRequest<IEnumerable<OperationDto>>;
}
