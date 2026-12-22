using Microsoft.EntityFrameworkCore;
using Pulse.Application.Interfaces;
using Pulse.Application.Services;
using Pulse.Infrastructure.Persistence;
using Pulse.Infrastructure.Persistence.Repositories;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<PulseDbContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("PulseDb")));

builder.Services.AddScoped<IMonitorRepository, MonitorRepository>();
builder.Services.AddScoped<IMonitorService, MonitorService>();
builder.Services.AddScoped<IIncidentRepository, IncidentRepository>();
builder.Services.AddScoped<IIncidentService, IncidentService>();
builder.Services.AddScoped<IMonitorAnalyticsService, MonitorAnalyticsService>();
builder.Services.AddScoped<IMonitorCheckRepository, MonitorCheckRepository>();
builder.Services.AddCors(options =>
{
    options.AddPolicy("PulseWeb", policy =>
    {
        policy
            .WithOrigins("http://localhost:4200")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

builder.Services.AddControllers();
builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseCors("PulseWeb");

app.UseHttpsRedirection();
app.UseAuthorization();

app.MapControllers();

app.Run();

public partial class Program { }
