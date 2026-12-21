
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Pulse.Infrastructure.Persistence;

namespace Pulse.IntegrationTests.Infrastructure;

public class CustomWebApplicationFactory
    : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureAppConfiguration((context, config) =>
        {
            var settings = new ConfigurationBuilder()
                .AddUserSecrets<CustomWebApplicationFactory>()
                .Build();

            config.AddConfiguration(settings);
        });

        builder.ConfigureServices(services =>
        {
            var descriptor = services.SingleOrDefault(
                d => d.ServiceType == typeof(DbContextOptions<PulseDbContext>));

            if (descriptor is not null)
            {
                services.Remove(descriptor);
            }

            var configuration = new ConfigurationBuilder()
                .AddUserSecrets<CustomWebApplicationFactory>()
                .Build();

            var connectionString =
                configuration.GetConnectionString("PulseDb")
                ?? throw new InvalidOperationException(
                    "Integration test database connection string is missing.");

            services.AddDbContext<PulseDbContext>(options =>
                options.UseNpgsql(connectionString));

            var serviceProvider = services.BuildServiceProvider();

            using var scope = serviceProvider.CreateScope();

            var dbContext = scope.ServiceProvider
                .GetRequiredService<PulseDbContext>();

            dbContext.Database.Migrate();
        });
    }
}
