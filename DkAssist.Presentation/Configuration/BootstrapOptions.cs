namespace DkAssist.Presentation.Configuration;

public sealed class BootstrapOptions
{
    public const string SectionName = "Bootstrap";

    public string DemoBusinessName { get; set; } = "DkAssist Demo";
    public string DemoAdminEmail { get; set; } = "admin@demo.dkassist.local";
    public string? DemoAdminPassword { get; set; }
}
