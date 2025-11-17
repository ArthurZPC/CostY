using CostY.MainService.Database;
using CostY.MainService.Domain.Features.Accounts.Commands;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CostY.MainService.Domain.Features.Accounts.Handlers.Commands
{
    public class DeleteAccountCommandHandler : IRequestHandler<DeleteAccountCommand, int?>
    {
        private readonly MainDbContext _context;
        
        public DeleteAccountCommandHandler(MainDbContext context)
        {
            _context = context;
        }
        public async Task<int?> Handle(DeleteAccountCommand request, CancellationToken cancellationToken)
        {
            var accountToDelete = await _context.Accounts.FirstOrDefaultAsync(x => x.Id == request.Id);

            if (accountToDelete == null) { return null; }
            var accountId = accountToDelete.Id;

            _context.Accounts.Remove(accountToDelete);
            await _context.SaveChangesAsync();

            return accountId;
        }
    }
}
