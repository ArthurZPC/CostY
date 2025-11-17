using CostY.AIService.API.Contracts;
using CostY.AIService.API.Services.Interfaces.AI;
using CostY.AIService.Messaging.Services;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;
using System.Text.Json;

namespace CostY.AIService.API.Services.Implementation.AI
{
    public class ParserService : IParserService
    {
        private readonly Kernel _kernel;
        private readonly CategoriesRequester _categoriesRequester;
        private readonly AccountsRequester _accountsRequester;
        
        public ParserService(Kernel kernel, 
            CategoriesRequester categoriesRequester,
            AccountsRequester accountsRequester)
        {
            _kernel = kernel;
            _categoriesRequester = categoriesRequester;
            _accountsRequester = accountsRequester;
        }

        public async Task<AIParserResponse> ParseAsync(string userInput)
        {
            var categories = await _categoriesRequester.RequestAsync();
            var formattedCategories = categories.Select(x => $"{x.Id} - {x.Name}");

            var accounts = await _accountsRequester.RequestAsync();
            var formattedAccounts = accounts.Select(x => $"{x.Id} - {x.Name}");

            var systemPromptPath = Path.Combine(Directory.GetCurrentDirectory(), "Prompts", "LLMSystemPrompt.txt");
            var systemPrompt = File.ReadAllText(systemPromptPath);

            var chatHistory = new ChatHistory();
            var formattedSystemPrompt = systemPrompt.Replace("{categories}", string.Join("\r\n", formattedCategories));
            formattedSystemPrompt = formattedSystemPrompt.Replace("{accounts}", string.Join("\r\n", formattedAccounts));

            Console.WriteLine(formattedSystemPrompt);

            chatHistory.AddSystemMessage(formattedSystemPrompt);
            chatHistory.AddUserMessage(userInput);

            var chatCompletion = _kernel.GetRequiredService<IChatCompletionService>();

            var response = await chatCompletion.GetChatMessageContentAsync(chatHistory, null, _kernel);

            var parserResponse = JsonSerializer.Deserialize<AIParserResponse>(response.Content);

            parserResponse.Success = true;

            return parserResponse;
        }
    }
}
