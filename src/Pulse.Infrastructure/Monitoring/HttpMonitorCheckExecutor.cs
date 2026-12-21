using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using Pulse.Application.DTOs.Monitoring;
using Pulse.Application.Interfaces;
using Pulse.Core.Entities;
using MonitorEntity = Pulse.Core.Entities.Monitor;

namespace Pulse.Infrastructure.Monitoring;

public class HttpMonitorCheckExecutor(
    PublicEndpointResolver endpointResolver)
    : IMonitorCheckExecutor
{
    public async Task<MonitorCheckResult> ExecuteAsync(
        MonitorEntity monitor,
        CancellationToken cancellationToken = default)
    {
        var stopwatch = Stopwatch.StartNew();

        using var timeoutCts =
            CancellationTokenSource.CreateLinkedTokenSource(
                cancellationToken);

        timeoutCts.CancelAfter(
            TimeSpan.FromSeconds(monitor.TimeoutSeconds));

        try
        {
            var uri = new Uri(monitor.TargetUrl);

            // Resolve and validate the destination before connecting.
            var addresses = await endpointResolver.ResolveAsync(
                uri,
                timeoutCts.Token);

            // Connect only to the previously validated addresses.
            using var handler = new SocketsHttpHandler
            {
                AllowAutoRedirect = false,
                UseProxy = false,

                ConnectCallback = async (context, token) =>
                {
                    Exception? lastException = null;

                    foreach (var address in addresses)
                    {
                        var socket = new Socket(
                            address.AddressFamily,
                            SocketType.Stream,
                            ProtocolType.Tcp);

                        try
                        {
                            await socket.ConnectAsync(
                                new IPEndPoint(
                                    address,
                                    context.DnsEndPoint.Port),
                                token);

                            return new NetworkStream(
                                socket,
                                ownsSocket: true);
                        }
                        catch (Exception ex)
                            when (ex is SocketException or
                                  OperationCanceledException)
                        {
                            socket.Dispose();
                            lastException = ex;

                            if (ex is OperationCanceledException)
                                throw;
                        }
                    }

                    throw new HttpRequestException(
                        "Could not connect to the validated destination.",
                        lastException);
                }
            };

            using var client = new HttpClient(handler)
            {
                Timeout = Timeout.InfiniteTimeSpan
            };

            using var request = new HttpRequestMessage(
                HttpMethod.Get,
                uri);

            using var response = await client.SendAsync(
                request,
                HttpCompletionOption.ResponseHeadersRead,
                timeoutCts.Token);

            stopwatch.Stop();

            var statusCode = (int)response.StatusCode;

            var isSuccessful =
                statusCode == monitor.ExpectedStatusCode;

            return new MonitorCheckResult(
                isSuccessful,
                statusCode,
                stopwatch.ElapsedMilliseconds,
                DateTime.UtcNow,
                isSuccessful
                    ? null
                    : $"Expected HTTP {monitor.ExpectedStatusCode}, received HTTP {statusCode}.");
        }
        catch (OperationCanceledException)
            when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (OperationCanceledException)
        {
            stopwatch.Stop();

            return CreateFailure(
                stopwatch.ElapsedMilliseconds,
                "The HTTP request timed out.");
        }
        catch (Exception ex) when (
            ex is HttpRequestException or
            SocketException or
            InvalidOperationException or
            UriFormatException or
            ArgumentException)
        {
            stopwatch.Stop();

            return CreateFailure(
                stopwatch.ElapsedMilliseconds,
                ex.Message);
        }
    }

    private static MonitorCheckResult CreateFailure(
        long responseTimeMs,
        string errorMessage)
    {
        return new MonitorCheckResult(
            false,
            null,
            responseTimeMs,
            DateTime.UtcNow,
            errorMessage);
    }
}
