using CostY.MainService.Domain.DTOs;
using MediatR;

namespace CostY.MainService.Domain.Features.Categories.Queries
{
    public record GetCategoryByIdQuery(int Id) : IRequest<CategoryDto?>;
}
