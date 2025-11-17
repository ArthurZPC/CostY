using MediatR;

namespace CostY.MainService.Domain.Features.Categories.Commands
{
    public record DeleteCategoryCommand(int Id) : IRequest<int?>;
}
