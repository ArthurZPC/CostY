using CostY.MainService.Database;
using CostY.MainService.Domain.DTOs;
using CostY.MainService.Domain.Features.Categories.Queries;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CostY.MainService.Domain.Features.Categories.Handlers.Queries
{
    public class GetCategoriesByNameHandler : IRequestHandler<GetCategoriesByNameQuery, IEnumerable<CategoryDto>>
    {
        private readonly MainDbContext _context;

        public GetCategoriesByNameHandler(MainDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<CategoryDto>> Handle(GetCategoriesByNameQuery request, CancellationToken cancellationToken)
        {
            return await _context.Categories
                .Where(x => x.Name.ToLower().Contains(request.Name))
                .AsNoTracking()
                .Select(x => new CategoryDto(x.Id, x.Name, x.Type))
                .ToListAsync();
        }
    }
}
