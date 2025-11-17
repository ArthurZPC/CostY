using CostY.AIService.API.Options;
using CostY.AIService.API.Services.Implementation.AI;
using CostY.AIService.API.Services.Interfaces.AI;
using CostY.AIService.Messaging.Services;
using CostY.Messaging.Contracts.Messages.Accounts;
using CostY.Messaging.Contracts.Messages.Categories;
using CostY.Messaging.Contracts.Options;
using MassTransit;
using Microsoft.Extensions.Options;
using Microsoft.SemanticKernel;
using OllamaSharp;

namespace CostY.AIService.API.Extensions
{
    public static class ServicesExtensions
    {
        public static IServiceCollection AddKernel(this IServiceCollection services, ConfigurationManager configuration)
        {
            var ollamaOptions = configuration.GetSection("Ollama")
                .Get<OllamaOptions>();

            var ollamaUrl = ollamaOptions.Host;
            var ollamaModel = ollamaOptions.Model;

            var ollamaClient = new OllamaApiClient(ollamaUrl, ollamaModel);

            var kernelBuilder = Kernel.CreateBuilder()
                .AddOllamaChatCompletion(ollamaClient);

            var kernel = kernelBuilder.Build();

            services.AddTransient((sp) =>
            {
                return kernel;
            });

            return services;
        }

        public static IServiceCollection ConfigureCustomOptions(this IServiceCollection services, ConfigurationManager configuration)
        {
            services.Configure<RabbitMqOptions>(configuration.GetSection("RabbitMq"));
            services.Configure<OllamaOptions>(configuration.GetSection("Ollama"));
            services.Configure<WhisperOptions>(configuration.GetSection("Whisper"));

            return services;
        }

        public static IServiceCollection AddMessaging(this IServiceCollection services, ConfigurationManager configuration)
        {
            services.AddMassTransit(x =>
            {
                x.AddRequestClient<CategoriesRequested>();
                x.AddRequestClient<AccountsRequested>();

                x.UsingRabbitMq((context, cfg) =>
                {
                    var rabbitMqOptions = context.GetRequiredService<IOptions<RabbitMqOptions>>().Value;
                    cfg.Host(rabbitMqOptions.Host, rabbitMqOptions.Port, "/", h =>
                    {
                        h.Username(rabbitMqOptions.Username);
                        h.Password(rabbitMqOptions.Password);
                    });
                });
            });

            return services;
        }

        public static IServiceCollection RegisterCustomServices(this IServiceCollection services)
        {
            services.AddTransient<ISpeechToTextService, SpeechToTextService>();
            services.AddTransient<IParserService, ParserService>();
            services.AddTransient<CategoriesRequester>();
            services.AddTransient<AccountsRequester>();

            return services;
        }
    }
}
