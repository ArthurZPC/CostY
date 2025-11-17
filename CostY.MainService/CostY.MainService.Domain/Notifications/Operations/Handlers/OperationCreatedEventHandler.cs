using CostY.MainService.Database;
using CostY.MainService.Database.Entities.Enums;
using CostY.MainService.Domain.Notifications.Operations.Events;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CostY.MainService.Domain.Notifications.Operations.Handlers
{
    public class OperationCreatedEventHandler : INotificationHandler<OperationCreatedEvent>
    {
        private readonly MainDbContext _context;
        public OperationCreatedEventHandler(MainDbContext context) 
        {
            _context = context;
        }

        public async Task Handle(OperationCreatedEvent notification, CancellationToken cancellationToken)
        {
            var accountToUpdate = await _context.Accounts.FirstOrDefaultAsync(x => x.Id == notification.AccountId);
            if (accountToUpdate == null) { return; }

            accountToUpdate.Balance += notification.CategoryType == CategoryType.Income ?
                notification.Amount
                : -notification.Amount;

            await _context.SaveChangesAsync();
        }
    }
}
