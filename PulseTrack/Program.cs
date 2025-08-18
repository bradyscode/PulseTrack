using PulseTrack.Hubs;
using PulseTrack.Interface;
using PulseTrack.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddSingleton<IPatientHandler, PatientHandler>();
builder.Services.AddSingleton<IAlertHandler, AlertHandler>();

builder.Services.AddHostedService<VitalsService>();
builder.Services.AddSignalR();

var app = builder.Build();
app.MapHub<AlertHub>("/alertHub");

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
public partial class Program { }