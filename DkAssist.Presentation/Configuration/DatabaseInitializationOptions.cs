namespace DkAssist.Presentation.Configuration;

/// <summary>
/// Controls database operations performed during application startup.
/// </summary>
public sealed class DatabaseInitializationOptions
{
    public const string SectionName = "DatabaseInitialization";

    public bool ApplyMigrations { get; set; }

    public bool SeedDemoData { get; set; }
}
