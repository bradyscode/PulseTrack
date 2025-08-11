
using Microsoft.AspNetCore.Connections;
using Microsoft.AspNetCore.SignalR;
using PulseTrack.Hubs;
using PulseTrack.Interface;
using PulseTrack.Models;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;
using System.Text.Json;

namespace PulseTrack.Services
{
    public class VitalsService : BackgroundService
    {
        private readonly IPatientHandler _patientHandler;
        private readonly IHubContext<AlertHub> _hubContext;
        private readonly IAlertHandler _alertHandler;

        public VitalsService(IPatientHandler patientHandler, IHubContext<AlertHub> hubContext, IAlertHandler alertHandler)
        {
            _patientHandler = patientHandler;
            _hubContext = hubContext;
            _alertHandler = alertHandler;
        }
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            var alert = false;
            var factory = new ConnectionFactory() { HostName = "localhost" };
            using var connection = await factory.CreateConnectionAsync();
            using var channel = await connection.CreateChannelAsync();

            // Declare (or check) the queue to consume from
            await channel.QueueDeclareAsync(
                queue: "patient",
                durable: true, // must match the producer's queue settings
                exclusive: false, // can be used by other connections
                autoDelete: false, // don’t delete when the last consumer disconnects
                arguments: null);

            // Define a consumer and start listening
            var consumer = new AsyncEventingBasicConsumer(channel);
            consumer.ReceivedAsync += async (sender, eventArgs) =>
            {
                byte[] body = eventArgs.Body.ToArray();
                string message = Encoding.UTF8.GetString(body);
                var patientInformation = JsonSerializer.Deserialize<Vitals>(message);

                Console.WriteLine($"Received: Patient - {patientInformation.PatientId}");

                var alert = _patientHandler.HasHighVitals(patientInformation);

                if (alert)
                {
                    await _alertHandler.HandleAlertAsync(patientInformation);

                    await _hubContext.Clients.All.SendAsync("ReceiveAlert", patientInformation);
                }

                // Acknowledge the message
                await ((AsyncEventingBasicConsumer)sender)
                    .Channel.BasicAckAsync(eventArgs.DeliveryTag, multiple: false);
            };
            await channel.BasicConsumeAsync("patient", autoAck: false, consumer);

        }
    }
}
