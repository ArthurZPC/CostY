using CostY.MainService.Database;
using CostY.MainService.Domain.DTOs;
using CostY.MainService.Domain.Features.Categories.Queries;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CostY.MainService.Domain.Features.Categories.Handlers.Queries
{
    public class GetCategoryByIdHandler : IRequestHandler<GetCategoryByIdQuery, CategoryDto?>
    {
        private readonly MainDbContext _context;
        public GetCategoryByIdHandler(MainDbContext context)
        {
            _context = context;
        }

        public async Task<CategoryDto?> Handle(GetCategoryByIdQuery request, CancellationToken cancellationToken)
        {
            return await _context.Categories
                .Where(x => x.Id == request.Id)
                .AsNoTracking()
                .Select(x => new CategoryDto(x.Id, x.Name, x.Type))
                .FirstOrDefaultAsync();
        }
    }
}
