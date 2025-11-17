using CostY.MainService.Database;
using CostY.MainService.Domain.DTOs;
using CostY.MainService.Domain.Features.Operations.Queries;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CostY.MainService.Domain.Features.Operations.Handlers.Queries
{
    public class GetAllOperationsPagedHandler : IRequestHandler<GetAllOperationsPagedQuery, IEnumerable<OperationDto>>
    {
        private readonly MainDbContext _context;

        public GetAllOperationsPagedHandler(MainDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<OperationDto>> Handle(GetAllOperationsPagedQuery request, CancellationToken cancellationToken)
        {
            return await _context.Operations
                .Include(x => x.Category)
                .Include(x => x.Account)
                .AsNoTracking()
                .Skip(request.Offset * request.PageSize)
                .Take(request.PageSize)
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
