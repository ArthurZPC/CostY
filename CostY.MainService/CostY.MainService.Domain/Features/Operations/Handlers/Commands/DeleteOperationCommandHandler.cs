using CostY.MainService.Database;
using CostY.MainService.Domain.Features.Operations.Commands;
using CostY.MainService.Domain.Notifications.Operations.Events;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CostY.MainService.Domain.Features.Operations.Handlers.Commands
{
    public class DeleteOperationCommandHandler : IRequestHandler<DeleteOperationCommand, Guid?>
    {
        private readonly MainDbContext _context;
        private readonly IMediator _mediator;

        public DeleteOperationCommandHandler(MainDbContext context, IMediator mediator)
        {
            _context = context;
            _mediator = mediator;
        }

        public async Task<Guid?> Handle(DeleteOperationCommand request, CancellationToken cancellationToken)
        {
            var operationToDelete = await _context.Operations
                .Include(x => x.Category)
                .FirstOrDefaultAsync(x => x.Id == request.Id);

            if (operationToDelete == null) { return null; }
            var operationId = operationToDelete.Id;
            var accountId = operationToDelete.AccountId;
            var amount = operationToDelete.Amount;
            var categoryType = operationToDelete.Category.Type;

            _context.Operations.Remove(operationToDelete);
            await _context.SaveChangesAsync();

            await _mediator.Publish(new OperationDeletedEvent
            {
                AccountId = accountId,
                Amount = amount,
                Type = categoryType,
            });

            return operationId;
        }
    }
}
