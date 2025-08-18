using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text;
using RabbitMQ.Client;

public class DeviceSimulator
{
    public static async Task Main(string[] args)
    {
        var factory = new ConnectionFactory() { HostName = "localhost" };
        using var connection = await factory.CreateConnectionAsync();
        using var channel = await connection.CreateChannelAsync();

        await channel.QueueDeclareAsync(
            queue: "patient",
            durable: true, // save to disk so the queue isn’t lost on broker restart
            exclusive: false, // can be used by other connections
            autoDelete: false, // don’t delete when the last consumer disconnects
            arguments: null);

        var rand = new Random();
        var patientVitals = new Vitals
        {
            PatientId = Guid.NewGuid(),
            HeartRate = rand.Next(60,150),
            BloodPressure = $"{rand.Next(60,210)}/{rand.Next(20,110)}",
            Tempature=98.5F
        };
        var message = JsonSerializer.Serialize(patientVitals);
        var body = Encoding.UTF8.GetBytes(message);

        // Publish the message
        await channel.BasicPublishAsync(
            exchange: string.Empty, // default exchange
            routingKey: "patient",
            mandatory: true, // fail if the message can’t be routed
            basicProperties: new BasicProperties { Persistent = true }, // message will be saved to disk
            body: body);

        Console.WriteLine($"Sent: {message}");

    }
}
internal sealed class Vitals
{
    public Guid PatientId { get; set; }
    public int HeartRate { get; set; }
    public string BloodPressure { get; set; }
    public float Tempature { get; set; }
}

