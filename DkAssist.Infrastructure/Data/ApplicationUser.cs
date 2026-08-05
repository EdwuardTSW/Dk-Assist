using DkAssist.Domain.Models;
using Microsoft.AspNetCore.Identity;

namespace DkAssist.Infrastructure.Data;

public class ApplicationUser : IdentityUser
{
    public int NegocioId { get; set; }
    public Negocio? Negocio { get; set; }
}
