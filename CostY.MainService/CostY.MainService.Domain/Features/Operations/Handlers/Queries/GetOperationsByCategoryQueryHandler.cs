using CostY.MainService.Database;
using CostY.MainService.Domain.DTOs;
using CostY.MainService.Domain.Features.Operations.Queries;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CostY.MainService.Domain.Features.Operations.Handlers.Queries
{
    public class GetOperationsByCategoryQueryHandler : IRequestHandler<GetOperationsByCategoryQuery, IEnumerable<OperationDto>>
    {
        private readonly MainDbContext _context;

        public GetOperationsByCategoryQueryHandler(MainDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<OperationDto>> Handle(GetOperationsByCategoryQuery request, CancellationToken cancellationToken)
        {
            return await _context.Operations
                .Include(x => x.Category)
                .Include(x => x.Account)
                .AsNoTracking()
                .Where(x => x.CategoryId == request.CategoryId)
                .Select(x => new OperationDto(
                    x.Id,
                    x.Amount,
                    new AccountDto(x.Account.Id, x.Account.Name, x.Account.Balance),
                    new CategoryDto(x.Category.Id, x.Category.Name, x.Category.Type),
                    x.CreatedDate
                    ))
                .ToListAsync();
        }
    }
}
