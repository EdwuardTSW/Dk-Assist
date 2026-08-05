using System.Security.Claims;
using Microsoft.AspNetCore.Http;

namespace DkAssist.Infrastructure.Data;

public sealed class HttpTenantProvider(IHttpContextAccessor httpContextAccessor) : ITenantProvider
{
    public int NegocioId => int.TryParse(
        httpContextAccessor.HttpContext?.User.FindFirstValue("NegocioId"), out var negocioId)
        ? negocioId
        : 0;
}
