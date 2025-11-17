using CostY.MainService.Domain.DTOs;
using MediatR;

namespace CostY.MainService.Domain.Features.Categories.Queries
{
    public record GetCategoriesByNameQuery(string Name) : IRequest<IEnumerable<CategoryDto>>;
}
