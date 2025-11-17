using CostY.MainService.Database;
using CostY.MainService.Database.Entities;
using CostY.MainService.Database.Entities.Enums;
using CostY.MainService.Domain.Features.Operations.Commands;
using CostY.MainService.Domain.Notifications.Operations.Events;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CostY.MainService.Domain.Features.Operations.Handlers.Commands
{
    public class CreateOperationCommandHandler : IRequestHandler<CreateOperationCommand, Guid>
    {
        private readonly MainDbContext _context;
        private readonly IMediator _mediator;

        public CreateOperationCommandHandler(MainDbContext context, IMediator mediator)
        {
            _context = context;
            _mediator = mediator;
        }

        public async Task<Guid> Handle(CreateOperationCommand request, CancellationToken cancellationToken)
        {
            var category = await _context.Categories.FirstOrDefaultAsync(x => x.Id == request.CategoryId);
            if (category == null) { throw new Exception("Bad Category"); }

            var operationToAdd = new Operation
            {
                Amount = request.Amount,
                AccountId = request.AccountId,
                CategoryId = request.CategoryId,
                CreatedDate = DateTime.Now,
            };

            await _context.Operations.AddAsync(operationToAdd);
            await _context.SaveChangesAsync();

            await _mediator.Publish(new OperationCreatedEvent
            {
                Id = operationToAdd.Id,
                AccountId = operationToAdd.AccountId,
                CategoryId = operationToAdd.CategoryId,
                CategoryType = category.Type,
                Amount = operationToAdd.Amount,
                CreatedDate = operationToAdd.CreatedDate,
            });

            return operationToAdd.Id;
        }
    }
}
