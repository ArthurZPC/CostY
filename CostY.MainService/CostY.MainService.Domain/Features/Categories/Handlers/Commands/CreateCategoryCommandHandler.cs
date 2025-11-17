using CostY.MainService.Database;
using CostY.MainService.Database.Entities;
using CostY.MainService.Domain.Features.Categories.Commands;
using MediatR;

namespace CostY.MainService.Domain.Features.Categories.Handlers.Commands
{
    public class CreateCategoryCommandHandler : IRequestHandler<CreateCategoryCommand, int>
    {
        private readonly MainDbContext _context;

        public CreateCategoryCommandHandler(MainDbContext context) 
        {
            _context = context;
        }

        public async Task<int> Handle(CreateCategoryCommand request, CancellationToken cancellationToken)
        {
            var categoryToAdd = new Category
            {
                Name = request.Name,
                Type = request.Type,
            };

            await _context.AddAsync(categoryToAdd);
            await _context.SaveChangesAsync();

            return categoryToAdd.Id;
        }
    }
}
