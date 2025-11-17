using CostY.MainService.Database.Entities.Enums;
using MediatR;

namespace CostY.MainService.Domain.Features.Categories.Commands
{
    public record UpdateCategoryCommand(int Id, string? Name, CategoryType? Type) : IRequest;
}
