using CostY.MainService.Database.Entities.Enums;
using MediatR;

namespace CostY.MainService.Domain.Features.Categories.Commands
{
    public record CreateCategoryCommand(string Name, CategoryType Type) : IRequest<int>;
}
