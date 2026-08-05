using DkAssist.Presentation.Configuration;
using Microsoft.Extensions.Options;

namespace DkAssist.Presentation.Services;

/// <summary>
/// Converts between the configured business civil time and UTC instants.
/// </summary>
public sealed class BusinessTimeService
{
    private readonly TimeZoneInfo timeZone;
    private readonly TimeProvider timeProvider;

    public BusinessTimeService(IOptions<BusinessTimeOptions> options, TimeProvider timeProvider)
    {
        if (string.IsNullOrWhiteSpace(options.Value.TimeZoneId))
        {
            throw new InvalidOperationException("A business time zone must be configured before the application starts.");
        }

        try
        {
            timeZone = TimeZoneInfo.FindSystemTimeZoneById(options.Value.TimeZoneId);
        }
        catch (TimeZoneNotFoundException exception)
        {
            throw new InvalidOperationException("The configured business time zone is not available on this host.", exception);
        }
        catch (InvalidTimeZoneException exception)
        {
            throw new InvalidOperationException("The configured business time zone is invalid.", exception);
        }

        this.timeProvider = timeProvider;
    }

    public DateTime GetBusinessNow()
    {
        return TimeZoneInfo.ConvertTimeFromUtc(timeProvider.GetUtcNow().UtcDateTime, timeZone);
    }

    public DateTime ToUtc(DateTime businessTime)
    {
        if (businessTime.Kind != DateTimeKind.Unspecified)
        {
            throw new InvalidOperationException("Appointment times must be submitted as business local time.");
        }

        if (timeZone.IsInvalidTime(businessTime))
        {
            throw new InvalidOperationException("The appointment time does not exist in the configured business time zone.");
        }

        if (timeZone.IsAmbiguousTime(businessTime))
        {
            throw new InvalidOperationException("The appointment time is ambiguous in the configured business time zone.");
        }

        return TimeZoneInfo.ConvertTimeToUtc(businessTime, timeZone);
    }

    public DateTime ToBusinessTime(DateTime appointmentTime)
    {
        if (appointmentTime.Kind == DateTimeKind.Unspecified)
        {
            // Existing SQLite values are civil times and must not be reinterpreted.
            return appointmentTime;
        }

        if (appointmentTime.Kind != DateTimeKind.Utc)
        {
            throw new InvalidOperationException("Stored appointment times must be UTC.");
        }

        return TimeZoneInfo.ConvertTimeFromUtc(appointmentTime, timeZone);
    }

    public bool IsFutureBusinessTime(DateTime businessTime) => businessTime > GetBusinessNow();
}
