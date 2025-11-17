using CostY.Messaging.Contracts.Messages.Categories;
using MassTransit;

namespace CostY.AIService.Messaging.Services
{
    public class CategoriesRequester
    {
        private readonly IRequestClient<CategoriesRequested> _client;

        public CategoriesRequester(IRequestClient<CategoriesRequested> client)
        {
            _client = client;
        }

        public async Task<IEnumerable<CategoryResponse>> RequestAsync()
        {
            var response = await _client.GetResponse<CategoriesResponse>(new
            {
                RequestId = Guid.NewGuid()
            });

            return response.Message.Categories;
        }
    }
}
