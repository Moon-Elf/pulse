
namespace Pulse.Core.Entities;

public class Monitor
{
    private Monitor() { } // Required by EF Core

    public Monitor(
        string name,
        string targetUrl,
        int checkIntervalSeconds = 60,
        int timeoutSeconds = 10,
        int expectedStatusCode = 200)
    {
        Id = Guid.NewGuid();
        CreatedAtUtc = DateTime.UtcNow;

        UpdateSettings(
            name,
            targetUrl,
            checkIntervalSeconds,
            timeoutSeconds,
            expectedStatusCode);
    }

    public Guid Id { get; private set; }

    public string Name { get; private set; } = string.Empty;

    public string TargetUrl { get; private set; } = string.Empty;

    public int CheckIntervalSeconds { get; private set; }

    public int TimeoutSeconds { get; private set; }

    public int ExpectedStatusCode { get; private set; }

    public bool IsEnabled { get; private set; } = true;

    public DateTime CreatedAtUtc { get; private set; }

    public DateTime? UpdatedAtUtc { get; private set; }

    public void UpdateSettings(
        string name,
        string targetUrl,
        int checkIntervalSeconds,
        int timeoutSeconds,
        int expectedStatusCode)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentException.ThrowIfNullOrWhiteSpace(targetUrl);

        name = name.Trim();
        targetUrl = targetUrl.Trim();

        if (name.Length > 100)
            throw new ArgumentException("Name cannot exceed 100 characters.");

        if (!Uri.TryCreate(targetUrl, UriKind.Absolute, out var uri) ||
            (uri.Scheme != Uri.UriSchemeHttp &&
             uri.Scheme != Uri.UriSchemeHttps))
        {
            throw new ArgumentException("Target URL must be a valid HTTP or HTTPS URL.");
        }

        if (checkIntervalSeconds < 30 || checkIntervalSeconds > 86400)
            throw new ArgumentOutOfRangeException(nameof(checkIntervalSeconds));

        if (timeoutSeconds < 1 || timeoutSeconds > 60)
            throw new ArgumentOutOfRangeException(nameof(timeoutSeconds));

        if (expectedStatusCode < 100 || expectedStatusCode > 599)
            throw new ArgumentOutOfRangeException(nameof(expectedStatusCode));

        Name = name;
        TargetUrl = targetUrl;
        CheckIntervalSeconds = checkIntervalSeconds;
        TimeoutSeconds = timeoutSeconds;
        ExpectedStatusCode = expectedStatusCode;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void Enable()
    {
        IsEnabled = true;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void Disable()
    {
        IsEnabled = false;
        UpdatedAtUtc = DateTime.UtcNow;
    }
}
