using CostY.MainService.Database;
using CostY.MainService.Domain.DTOs;
using CostY.MainService.Domain.Features.Categories.Queries;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CostY.MainService.Domain.Features.Categories.Handlers.Queries
{
    public class GetAllCategoriesHandler : IRequestHandler<GetAllCategoriesQuery, IEnumerable<CategoryDto>>
    {
        private readonly MainDbContext _context;
        
        public GetAllCategoriesHandler(MainDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<CategoryDto>> Handle(GetAllCategoriesQuery request, CancellationToken cancellationToken)
        {
            return await _context.Categories
                .AsNoTracking()
                .Select(x => new CategoryDto(x.Id, x.Name, x.Type))
                .ToListAsync();
        }
    }
}
