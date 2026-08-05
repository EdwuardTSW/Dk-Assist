namespace DkAssist.Presentation.Configuration;

/// <summary>
/// Defines the time zone used to interpret appointment times entered by the business.
/// </summary>
public sealed class BusinessTimeOptions
{
    public const string SectionName = "BusinessTime";

    public string TimeZoneId { get; set; } = string.Empty;
}
