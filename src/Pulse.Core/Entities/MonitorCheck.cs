
namespace Pulse.Core.Entities;

public class MonitorCheck
{
    private MonitorCheck() { } // Required by EF Core

    public MonitorCheck(
        Guid monitorId,
        bool isSuccessful,
        int? statusCode,
        long responseTimeMs,
        DateTime checkedAtUtc,
        string? errorMessage = null)
    {
        if (monitorId == Guid.Empty)
            throw new ArgumentException("Monitor ID cannot be empty.");

        if (statusCode.HasValue &&
            (statusCode.Value < 100 || statusCode.Value > 599))
        {
            throw new ArgumentOutOfRangeException(nameof(statusCode));
        }

        if (responseTimeMs < 0)
            throw new ArgumentOutOfRangeException(nameof(responseTimeMs));

        if (checkedAtUtc.Kind != DateTimeKind.Utc)
            throw new ArgumentException("Check time must be UTC.");

        Id = Guid.NewGuid();
        MonitorId = monitorId;
        IsSuccessful = isSuccessful;
        StatusCode = statusCode;
        ResponseTimeMs = responseTimeMs;
        CheckedAtUtc = checkedAtUtc;
        ErrorMessage = errorMessage;
    }

    public Guid Id { get; private set; }

    public Guid MonitorId { get; private set; }

    public bool IsSuccessful { get; private set; }

    public int? StatusCode { get; private set; }

    public long ResponseTimeMs { get; private set; }

    public DateTime CheckedAtUtc { get; private set; }

    public string? ErrorMessage { get; private set; }
}
