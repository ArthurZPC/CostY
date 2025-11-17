using CostY.MainService.Domain.Features.Categories.Queries;
using CostY.Messaging.Contracts.Messages.Categories;
using MassTransit;
using MediatR;

namespace CostY.MainService.Messaging.Consumers
{
    public class CategoriesRequestedConsumer : IConsumer<CategoriesRequested>
    {
        private readonly IMediator _mediator;

        public CategoriesRequestedConsumer(IMediator mediator)
        {
            _mediator = mediator;
        }

        public async Task Consume(ConsumeContext<CategoriesRequested> context)
        {
            var categories = await _mediator.Send(new GetAllCategoriesQuery());

            await context.RespondAsync<CategoriesResponse>(
                new
                {
                    RequestId = context.Message.RequestId,
                    Categories = categories.Select(x => new CategoryResponse(x.Id, x.Name, x.Type.ToString()))
                });
        }
    }
}
