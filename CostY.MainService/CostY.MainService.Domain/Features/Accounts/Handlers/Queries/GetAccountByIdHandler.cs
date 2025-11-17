using CostY.MainService.Database;
using CostY.MainService.Domain.DTOs;
using CostY.MainService.Domain.Features.Accounts.Queries;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CostY.MainService.Domain.Features.Accounts.Handlers.Queries
{
    public class GetAccountByIdHandler : IRequestHandler<GetAccountByIdQuery, AccountDto?>
    {
        private readonly MainDbContext _context;

        public GetAccountByIdHandler(MainDbContext context)
        {
            _context = context;
        }

        public async Task<AccountDto?> Handle(GetAccountByIdQuery request, CancellationToken cancellationToken)
        {
            return await _context.Accounts
                .Where(x => x.Id == request.Id)
                .AsNoTracking()
                .Select(x => new AccountDto(x.Id, x.Name, x.Balance))
                .FirstOrDefaultAsync();
        }
    }
}
