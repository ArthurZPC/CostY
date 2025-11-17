using CostY.AIService.API.Contracts;

namespace CostY.AIService.API.Services.Interfaces.AI
{
    public interface IParserService
    {
        Task<AIParserResponse?> ParseAsync(string userInput);
    }
}
