namespace DkAssist.Presentation.Configuration;

public sealed class IdentityBootstrapOptions
{
    public const string SectionName = "IdentityBootstrap";
    public bool Enabled { get; set; }
    public string? Email { get; set; }
    public string? Password { get; set; }
}
