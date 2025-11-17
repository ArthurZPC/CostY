using CostY.MainService.Messaging.Consumers;
using CostY.Messaging.Contracts.Options;
using MassTransit;
using MassTransit.Configuration;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using System.Xml.Schema;

namespace CostY.MainService.Messaging.Extensions
{
    public static class ServicesExtensions
    {
        public static IServiceCollection AddMessaging(this IServiceCollection services, ConfigurationManager configuration)
        {
            services.AddMassTransit(x =>
            {
                x.AddConsumer<CategoriesRequestedConsumer>();
                x.AddConsumer<AccountsRequestedConsumer>();

                x.UsingRabbitMq((context, cfg) =>
                {
                    var rabbitMqOptions = context.GetRequiredService<IOptions<RabbitMqOptions>>().Value;

                    cfg.Host(rabbitMqOptions.Host, rabbitMqOptions.Port, "/", h =>
                    {
                        h.Username(rabbitMqOptions.Username);
                        h.Password(rabbitMqOptions.Password);
                    });

                    cfg.ReceiveEndpoint("categories-requested-queue", e =>
                    {
                        e.ConfigureConsumer<CategoriesRequestedConsumer>(context);
                    });

                    cfg.ReceiveEndpoint("accounts-requested-queue", e =>
                    {
                        e.ConfigureConsumer<AccountsRequestedConsumer>(context);
                    });
                });
            });

            return services;
        }
    }
}
