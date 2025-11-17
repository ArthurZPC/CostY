using CostY.MainService.Domain.Features.Accounts.Queries;
using CostY.Messaging.Contracts.Messages.Accounts;
using MassTransit;
using MediatR;

namespace CostY.MainService.Messaging.Consumers
{
    public class AccountsRequestedConsumer : IConsumer<AccountsRequested>
    {
        private readonly IMediator _mediator;

        public AccountsRequestedConsumer(IMediator mediator)
        {
            _mediator = mediator;
        }

        public async Task Consume(ConsumeContext<AccountsRequested> context)
        {
            var accounts = await _mediator.Send(new GetAllAccountsQuery());

            await context.RespondAsync<AccountsResponse>(
                new
                {
                    RequestId = context.Message.RequestId,
                    Accounts = accounts.Select(x => new AccountResponse(x.Id, x.Name, x.Balance))
                });
        }
    }
}
