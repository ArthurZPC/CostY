using CostY.MainService.Database;
using CostY.MainService.Domain.Features.Categories.Commands;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CostY.MainService.Domain.Features.Categories.Handlers.Commands
{
    public class UpdateCategoryCommandHandler : IRequestHandler<UpdateCategoryCommand>
    {
        private readonly MainDbContext _context;

        public UpdateCategoryCommandHandler(MainDbContext context)
        {
            _context = context;
        }

        public async Task Handle(UpdateCategoryCommand request, CancellationToken cancellationToken)
        {
            var categoryToUpdate = await _context.Categories.FirstOrDefaultAsync(x => x.Id == request.Id);

            if (categoryToUpdate == null) { return; }

            categoryToUpdate.Name = request.Name ?? categoryToUpdate.Name;
            categoryToUpdate.Type = request.Type ?? categoryToUpdate.Type;

            await _context.SaveChangesAsync();
        }
    }
}
