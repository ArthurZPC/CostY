using CostY.AIService.API.Contracts;

namespace CostY.AIService.API.Services.Interfaces.AI
{
    public interface ISpeechToTextService
    {
        Task<STTResponse?> TranscribeAsync(IFormFile audioFile, string modelPath);
    }
}
