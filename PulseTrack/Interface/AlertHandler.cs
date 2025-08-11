using PulseTrack.Models;
using RabbitMQ.Client;
using System.Text.Json;
using System.Text;

namespace PulseTrack.Interface
{
    public class AlertHandler : IAlertHandler
    {
        private readonly ILogger<PatientHandler> _logger;
        private const string QueueName = "highVitals";
        private readonly ConnectionFactory _factory;

        public AlertHandler(ILogger<PatientHandler> logger)
        {
            _logger = logger;
            _factory = new ConnectionFactory { HostName = "localhost" };
        }
        public async Task HandleAlertAsync(Vitals patientInformation)
        {
            try
            {
                using var connection = await _factory.CreateConnectionAsync();
                using var channel = await connection.CreateChannelAsync();

                await DeclareQueueAsync(channel);
                await PublishVitalsAsync(channel, patientInformation);

                _logger.LogInformation(
                    $"[ALERT LOGGED] Patient {patientInformation.PatientId} - Vitals out of range");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Failed to handle patient alert for {patientInformation.PatientId}");
                throw;
            }
        }

        private static async Task DeclareQueueAsync(IChannel channel)
        {
            await channel.QueueDeclareAsync(
                queue: QueueName,
                durable: true,
                exclusive: false,
                autoDelete: false,
                arguments: null);
        }

        private static async Task PublishVitalsAsync(IChannel channel, Vitals vitals)
        {
            var message = JsonSerializer.Serialize(vitals);
            var body = Encoding.UTF8.GetBytes(message);

            await channel.BasicPublishAsync(
                exchange: string.Empty,
                routingKey: QueueName,
                mandatory: true,
                basicProperties: new BasicProperties { Persistent = true },
                body: body);
        }
    }
}
