using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace DkAssist.Infrastructure.Data;

public sealed class DkRoleStore(DkAssistDbContext context) : IRoleStore<IdentityRole>
{
    public void Dispose() { }
    public async Task<IdentityResult> CreateAsync(IdentityRole role, CancellationToken cancellationToken) { context.Roles.Add(role); await context.SaveChangesAsync(cancellationToken); return IdentityResult.Success; }
    public async Task<IdentityResult> UpdateAsync(IdentityRole role, CancellationToken cancellationToken) { context.Roles.Update(role); await context.SaveChangesAsync(cancellationToken); return IdentityResult.Success; }
    public async Task<IdentityResult> DeleteAsync(IdentityRole role, CancellationToken cancellationToken) { context.Roles.Remove(role); await context.SaveChangesAsync(cancellationToken); return IdentityResult.Success; }
    public Task<string> GetRoleIdAsync(IdentityRole role, CancellationToken cancellationToken) => Task.FromResult(role.Id);
    public Task<string?> GetRoleNameAsync(IdentityRole role, CancellationToken cancellationToken) => Task.FromResult(role.Name);
    public Task SetRoleNameAsync(IdentityRole role, string? roleName, CancellationToken cancellationToken) { role.Name = roleName; return Task.CompletedTask; }
    public Task<string?> GetNormalizedRoleNameAsync(IdentityRole role, CancellationToken cancellationToken) => Task.FromResult(role.NormalizedName);
    public Task SetNormalizedRoleNameAsync(IdentityRole role, string? normalizedName, CancellationToken cancellationToken) { role.NormalizedName = normalizedName; return Task.CompletedTask; }
    public Task<IdentityRole?> FindByIdAsync(string roleId, CancellationToken cancellationToken) => context.Roles.SingleOrDefaultAsync(role => role.Id == roleId, cancellationToken);
    public Task<IdentityRole?> FindByNameAsync(string normalizedRoleName, CancellationToken cancellationToken) => context.Roles.SingleOrDefaultAsync(role => role.NormalizedName == normalizedRoleName, cancellationToken);
}
