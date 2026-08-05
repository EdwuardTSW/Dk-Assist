namespace DkAssist.Presentation.Configuration;

/// <summary>
/// Selects the relational database provider used by the application.
/// </summary>
public sealed class DatabaseOptions
{
    public const string SectionName = "Database";

    public string? Provider { get; set; }
}
