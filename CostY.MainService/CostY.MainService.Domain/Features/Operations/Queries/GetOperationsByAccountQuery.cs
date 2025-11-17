using CostY.MainService.Domain.DTOs;
using MediatR;

namespace CostY.MainService.Domain.Features.Operations.Queries
{
    public record GetOperationsByAccountQuery(int AccountId) : IRequest<IEnumerable<OperationDto>>;
}
