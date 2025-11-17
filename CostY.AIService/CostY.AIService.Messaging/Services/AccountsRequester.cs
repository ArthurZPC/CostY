using CostY.Messaging.Contracts.Messages.Accounts;
using MassTransit;

namespace CostY.AIService.Messaging.Services
{
    public class AccountsRequester
    {
        private readonly IRequestClient<AccountsRequested> _client;

        public AccountsRequester(IRequestClient<AccountsRequested> client)
        {
            _client = client;
        }
        public async Task<IEnumerable<AccountResponse>> RequestAsync()
        {
            var response = await _client.GetResponse<AccountsResponse>(new
            {
                RequestId = Guid.NewGuid()
            });

            return response.Message.Accounts;
        }
    }
}
