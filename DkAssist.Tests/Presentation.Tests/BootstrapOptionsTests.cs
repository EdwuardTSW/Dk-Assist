using DkAssist.Presentation.Configuration;

namespace DkAssist.Tests.Presentation.Tests;

public sealed class BootstrapOptionsTests
{
    [Fact]
    public void Defaults_IdentifyDemoTenantWithoutEmbeddingAPassword()
    {
        var options = new BootstrapOptions();

        Assert.Equal("DkAssist Demo", options.DemoBusinessName);
        Assert.Equal("admin@demo.dkassist.local", options.DemoAdminEmail);
        Assert.Null(options.DemoAdminPassword);
    }
}
