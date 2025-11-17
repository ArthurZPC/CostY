using CostY.MainService.Database;
using CostY.MainService.Domain.Features.Accounts.Commands;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CostY.MainService.Domain.Features.Accounts.Handlers.Commands
{
    public class UpdateAccountCommandHandler : IRequestHandler<UpdateAccountCommand>
    {
        private readonly MainDbContext _context;

        public UpdateAccountCommandHandler(MainDbContext context)
        {
            _context = context;
        }

        public async Task Handle(UpdateAccountCommand request, CancellationToken cancellationToken)
        {
            var accountToUpdate = await _context.Accounts.FirstOrDefaultAsync(x => x.Id == request.Id);

            if (accountToUpdate == null) { return; }

            accountToUpdate.Name = request.Name ?? accountToUpdate.Name;
            accountToUpdate.Balance = request.Balance ?? accountToUpdate.Balance;

            await _context.SaveChangesAsync();
        }
    }
}
