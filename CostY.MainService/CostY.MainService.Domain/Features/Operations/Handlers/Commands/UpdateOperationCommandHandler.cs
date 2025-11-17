using CostY.MainService.Database;
using CostY.MainService.Domain.Features.Operations.Commands;
using CostY.MainService.Domain.Notifications.Operations.Events;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CostY.MainService.Domain.Features.Operations.Handlers.Commands
{
    public class UpdateOperationCommandHandler : IRequestHandler<UpdateOperationCommand>
    {
        private readonly MainDbContext _context;
        private readonly IMediator _mediator;

        public UpdateOperationCommandHandler(MainDbContext context, IMediator mediator)
        {
            _context = context;
            _mediator = mediator;
        }

        public async Task Handle(UpdateOperationCommand request, CancellationToken cancellationToken)
        {
            var operationToUpdate = await _context.Operations
                .Include(x => x.Category)
                .FirstOrDefaultAsync(x => x.Id == request.Id);

            if (operationToUpdate == null) { return; }

            var oldCategoryId = operationToUpdate.CategoryId;
            var oldCategoryType = operationToUpdate.Category.Type;
            var oldAmount = operationToUpdate.Amount;
            var oldAccountId = operationToUpdate.AccountId;

            operationToUpdate.Amount = request.Amount ?? operationToUpdate.Amount;
            operationToUpdate.AccountId = request.AccountId ?? operationToUpdate.AccountId;
            operationToUpdate.CategoryId = request.CategoryId ?? operationToUpdate.CategoryId;

            await _context.SaveChangesAsync();

            var updatedOperation = await _context.Operations
                .Include(x => x.Category)
                .AsNoTracking()
                .FirstAsync(x => x.Id == request.Id);

            await _mediator.Publish(new OperationUpdatedEvent
            {
                Id = operationToUpdate.Id,

                NewAccountId = request.AccountId is not null ? operationToUpdate.AccountId : null,
                OldAccountId = oldAccountId,

                NewCategoryId = request.CategoryId is not null ? operationToUpdate.CategoryId : null,
                OldCategoryId = oldCategoryId,

                NewCategoryType = request.CategoryId is not null ? updatedOperation.Category.Type : null,
                OldCategoryType = oldCategoryType,

                NewAmount = request.Amount is not null ? operationToUpdate.Amount : null,
                OldAmount = oldAmount,
            });
        }
    }
}
