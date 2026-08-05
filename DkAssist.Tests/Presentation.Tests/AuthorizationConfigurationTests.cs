using System.Reflection;
using DkAssist.Domain.Authorization;
using DkAssist.Presentation.Authorization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DkAssist.Tests.Presentation.Tests;

public sealed class AuthorizationConfigurationTests
{
    [Fact]
    public void OperationalControllers_RequireEmployeePolicy()
    {
        var controllers = typeof(Program).Assembly.GetTypes()
            .Where(type => type.Namespace == "DkAssist.Presentation.Controllers"
                && type.Name is not "AccountController" and not "HomeController")
            .Where(type => typeof(Controller).IsAssignableFrom(type));

        foreach (var controller in controllers)
        {
            var authorization = controller.GetCustomAttribute<AuthorizeAttribute>();
            Assert.Equal(DkPolicies.Empleado, authorization?.Policy);
        }
    }

    [Fact]
    public void Roles_AreTheExactBusinessRoles()
    {
        Assert.Equal("Administrador", DkRoles.Administrador);
        Assert.Equal("Empleado", DkRoles.Empleado);
        Assert.Equal(DkRoles.Administrador, DkPolicies.Administrador);
        Assert.Equal(DkRoles.Empleado, DkPolicies.Empleado);
    }
}
