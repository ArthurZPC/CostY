using CostY.MainService.Database;
using CostY.MainService.Database.Entities;
using CostY.MainService.Domain.Features.Accounts.Commands;
using MediatR;

namespace CostY.MainService.Domain.Features.Accounts.Handlers.Commands
{
    public class CreateAccountCommandHandler : IRequestHandler<CreateAccountCommand, int>
    {
        private readonly MainDbContext _context;
        
        public CreateAccountCommandHandler(MainDbContext context)
        {
            _context = context;
        }

        public async Task<int> Handle(CreateAccountCommand request, CancellationToken cancellationToken)
        {
            var accountToAdd = new Account
            {
                Name = request.Name,
                Balance = request.Balance,
            };

            await _context.Accounts.AddAsync(accountToAdd);
            await _context.SaveChangesAsync();

            return accountToAdd.Id;
        }
    }
}
