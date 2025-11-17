using CostY.MainService.Database;
using CostY.MainService.Database.Entities.Enums;
using CostY.MainService.Domain.Notifications.Operations.Events;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CostY.MainService.Domain.Notifications.Operations.Handlers
{
    public class OperationDeletedEventHandler : INotificationHandler<OperationDeletedEvent>
    {
        private readonly MainDbContext _context;

        public OperationDeletedEventHandler(MainDbContext context)
        {
            _context = context;
        }
        public async Task Handle(OperationDeletedEvent notification, CancellationToken cancellationToken)
        {
            var accountToUpdate = _context.Accounts.FirstOrDefault(x => x.Id == notification.AccountId);

            if (accountToUpdate == null) { return; }

            accountToUpdate.Balance -= notification.Type == CategoryType.Income ?
                notification.Amount
                : -notification.Amount;

            await _context.SaveChangesAsync();
        }
    }
}
