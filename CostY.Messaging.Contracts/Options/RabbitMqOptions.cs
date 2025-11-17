namespace CostY.Messaging.Contracts.Options
{
    public class RabbitMqOptions
    {
        public string Host { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public ushort Port { get; set; }
    }
}
