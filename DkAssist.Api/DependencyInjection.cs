using DkAssist.Api.ExternalCatalogs;
using Microsoft.Extensions.DependencyInjection;

namespace DkAssist.Api;

/// <summary>
/// Registro de integraciones REST externas de DkAssist.
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddDkAssistExternalApis(this IServiceCollection services)
    {
        services.AddHttpClient<IProveedorCatalogoClient, FakeStoreCatalogClient>(client =>
        {
            client.BaseAddress = new Uri("https://fakestoreapi.com/");
            client.Timeout = TimeSpan.FromSeconds(15);
            client.DefaultRequestHeaders.UserAgent.ParseAdd("DkAssist/1.0");
        });

        services.AddHttpClient<IProveedorCatalogoClient, DummyJsonCatalogClient>(client =>
        {
            client.BaseAddress = new Uri("https://dummyjson.com/");
            client.Timeout = TimeSpan.FromSeconds(15);
            client.DefaultRequestHeaders.UserAgent.ParseAdd("DkAssist/1.0");
        });

        services.AddScoped<ProveedorCatalogoService>();

        return services;
    }
}
