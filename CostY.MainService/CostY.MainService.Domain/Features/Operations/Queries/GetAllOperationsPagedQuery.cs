using CostY.MainService.Domain.DTOs;
using MediatR;

namespace CostY.MainService.Domain.Features.Operations.Queries
{
    public record GetAllOperationsPagedQuery(int PageSize = 10, int Offset = 0) : IRequest<IEnumerable<OperationDto>>;
}
