using CostY.MainService.Database;
using CostY.MainService.Domain.Features.Categories.Commands;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CostY.MainService.Domain.Features.Categories.Handlers.Commands
{
    public class DeleteCategoryCommandHandler : IRequestHandler<DeleteCategoryCommand, int?>
    {
        private readonly MainDbContext _context;
        public DeleteCategoryCommandHandler(MainDbContext context) 
        { 
            _context = context;
        }

        public async Task<int?> Handle(DeleteCategoryCommand request, CancellationToken cancellationToken)
        {
            var categoryToDelete = await _context.Categories.FirstOrDefaultAsync(x => x.Id == request.Id);

            if (categoryToDelete == null) { return null; }
            var categoryId = categoryToDelete.Id;

            _context.Categories.Remove(categoryToDelete);
            await _context.SaveChangesAsync();

            return categoryId;
        }
    }
}
