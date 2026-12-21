using Pulse.Worker;
using Microsoft.EntityFrameworkCore;
using Pulse.Application.Interfaces;
using Pulse.Application.Services;
using Pulse.Infrastructure.Monitoring;
using Pulse.Infrastructure.Persistence;
using Pulse.Infrastructure.Persistence.Repositories;

var builder = Host.CreateApplicationBuilder(args);
builder.Logging.AddFilter(
    "Microsoft.EntityFrameworkCore.Database.Command",
    LogLevel.Warning);
var connectionString =
    builder.Configuration.GetConnectionString("PulseDb")
    ?? throw new InvalidOperationException(
        "PulseDb connection string is not configured.");

builder.Services.AddDbContext<PulseDbContext>(options =>
    options.UseNpgsql(connectionString));

builder.Services.AddScoped<IMonitorRepository, MonitorRepository>();

builder.Services.AddScoped<
    IMonitorCheckRepository,
    MonitorCheckRepository>();

builder.Services.AddScoped<
    IMonitoringService,
    MonitoringService>();

builder.Services.AddScoped<
    IIncidentRepository,
    IncidentRepository>();

builder.Services.AddSingleton<PublicEndpointResolver>();

builder.Services.AddTransient<
    IMonitorCheckExecutor,
    HttpMonitorCheckExecutor>();

builder.Services.AddHostedService<Worker>();

var host = builder.Build();

host.Run();
