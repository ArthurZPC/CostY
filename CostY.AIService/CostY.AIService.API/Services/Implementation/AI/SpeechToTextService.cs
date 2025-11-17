using CostY.AIService.API.Contracts;
using CostY.AIService.API.Options;
using CostY.AIService.API.Services.Interfaces.AI;
using Microsoft.Extensions.Options;
using System.Text;
using Whisper.net;
using Whisper.net.Logger;

namespace CostY.AIService.API.Services.Implementation.AI
{
    public class SpeechToTextService : ISpeechToTextService
    {
        private readonly WhisperOptions _whisperConfigOptions;
        public SpeechToTextService(IOptions<WhisperOptions> whisperConfigOptions)
        {
            _whisperConfigOptions = whisperConfigOptions.Value;
        }

        public async Task<STTResponse?> TranscribeAsync(IFormFile audioFile, string modelPath)
        {
            if (!Path.GetExtension(audioFile.FileName).Equals(".wav", StringComparison.OrdinalIgnoreCase)) { return null;  }

            using var stream = audioFile.OpenReadStream();

            var fullModelPath = Path.Combine(Directory.GetCurrentDirectory(), "AIModels", modelPath);

            var whisperOptions = new WhisperFactoryOptions 
            { 
                UseGpu = _whisperConfigOptions.UseGpu,
            };

            using var logging = LogProvider.AddConsoleLogging(WhisperLogLevel.Debug);

            using var factory = WhisperFactory.FromPath(fullModelPath, whisperOptions);

            using var whisper = factory.CreateBuilder()
                .WithLanguage("auto")
                .Build();

            if (stream != null)
            {
                var builder = new StringBuilder();

                await foreach (var segment in whisper.ProcessAsync(stream))
                {
                    builder.Append(segment?.Text);
                }

                var okResult = APIResult.Ok();

                return new STTResponse
                {
                    Success = okResult.Success,
                    Error = okResult.Error,
                    ParsedText = builder.ToString()
                };
            }

            return (STTResponse)APIResult.Fail("Voice recognition failed.");
        }
    }
}
