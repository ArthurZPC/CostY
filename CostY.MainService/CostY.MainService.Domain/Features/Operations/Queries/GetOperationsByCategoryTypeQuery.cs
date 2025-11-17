using CostY.MainService.Database.Entities.Enums;
using CostY.MainService.Domain.DTOs;
using MediatR;

namespace CostY.MainService.Domain.Features.Operations.Queries
{
    public record GetOperationsByCategoryTypeQuery(CategoryType Type) : IRequest<IEnumerable<OperationDto>>;
}