using CostY.MainService.Database;
using CostY.MainService.Database.Entities.Enums;
using CostY.MainService.Domain.Notifications.Operations.Events;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CostY.MainService.Domain.Notifications.Operations.Handlers
{
    public class OperationUpdatedEventHandler : INotificationHandler<OperationUpdatedEvent>
    {
        private readonly MainDbContext _context;

        public OperationUpdatedEventHandler(MainDbContext context)
        {
            _context = context;
        }

        public async Task Handle(OperationUpdatedEvent notification, CancellationToken cancellationToken)
        {
            var isUpdateNeeded = notification.NewCategoryId.HasValue ||
                notification.NewCategoryType.HasValue ||
                notification.NewAmount.HasValue ||
                notification.NewAccountId.HasValue;

            if (!isUpdateNeeded) { return; }

            var oldAccount = await _context.Accounts.FirstOrDefaultAsync(x => x.Id == notification.OldAccountId);
            if (oldAccount != null) 
            {
                oldAccount.Balance -= notification.OldCategoryType == CategoryType.Income
                    ? notification.OldAmount
                    : -notification.OldAmount;
            }

            var accountToUpdate = notification.OldAccountId == notification.NewAccountId || notification.NewAccountId == null
                ? oldAccount
                : await _context.Accounts.FirstOrDefaultAsync(x => x.Id == notification.NewAccountId);

            if (accountToUpdate != null)
            {
                var categoryType = notification.NewCategoryType ?? notification.OldCategoryType;
                var amount = notification.NewAmount ?? notification.OldAmount;

                accountToUpdate.Balance += categoryType == CategoryType.Income
                    ? amount
                    : -amount;
            }
            
            await _context.SaveChangesAsync();
        }
    }
}
