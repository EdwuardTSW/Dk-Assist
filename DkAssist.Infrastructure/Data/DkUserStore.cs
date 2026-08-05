using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace DkAssist.Infrastructure.Data;

public sealed class DkUserStore(DkAssistDbContext context) :
    IUserPasswordStore<ApplicationUser>, IUserEmailStore<ApplicationUser>,
    IUserRoleStore<ApplicationUser>, IUserSecurityStampStore<ApplicationUser>
{
    public void Dispose() { }
    public async Task<IdentityResult> CreateAsync(ApplicationUser user, CancellationToken cancellationToken)
    { context.Users.Add(user); await context.SaveChangesAsync(cancellationToken); return IdentityResult.Success; }
    public async Task<IdentityResult> UpdateAsync(ApplicationUser user, CancellationToken cancellationToken)
    { context.Users.Update(user); await context.SaveChangesAsync(cancellationToken); return IdentityResult.Success; }
    public async Task<IdentityResult> DeleteAsync(ApplicationUser user, CancellationToken cancellationToken)
    { context.Users.Remove(user); await context.SaveChangesAsync(cancellationToken); return IdentityResult.Success; }
    public Task<ApplicationUser?> FindByIdAsync(string userId, CancellationToken cancellationToken) => context.Users.SingleOrDefaultAsync(user => user.Id == userId, cancellationToken);
    public Task<ApplicationUser?> FindByNameAsync(string normalizedUserName, CancellationToken cancellationToken) => context.Users.SingleOrDefaultAsync(user => user.NormalizedUserName == normalizedUserName, cancellationToken);
    public Task<string> GetUserIdAsync(ApplicationUser user, CancellationToken cancellationToken) => Task.FromResult(user.Id);
    public Task<string?> GetUserNameAsync(ApplicationUser user, CancellationToken cancellationToken) => Task.FromResult(user.UserName);
    public Task SetUserNameAsync(ApplicationUser user, string? userName, CancellationToken cancellationToken) { user.UserName = userName; return Task.CompletedTask; }
    public Task<string?> GetNormalizedUserNameAsync(ApplicationUser user, CancellationToken cancellationToken) => Task.FromResult(user.NormalizedUserName);
    public Task SetNormalizedUserNameAsync(ApplicationUser user, string? normalizedName, CancellationToken cancellationToken) { user.NormalizedUserName = normalizedName; return Task.CompletedTask; }
    public Task SetPasswordHashAsync(ApplicationUser user, string? passwordHash, CancellationToken cancellationToken) { user.PasswordHash = passwordHash; return Task.CompletedTask; }
    public Task<string?> GetPasswordHashAsync(ApplicationUser user, CancellationToken cancellationToken) => Task.FromResult(user.PasswordHash);
    public Task<bool> HasPasswordAsync(ApplicationUser user, CancellationToken cancellationToken) => Task.FromResult(user.PasswordHash is not null);
    public Task SetEmailAsync(ApplicationUser user, string? email, CancellationToken cancellationToken) { user.Email = email; return Task.CompletedTask; }
    public Task<string?> GetEmailAsync(ApplicationUser user, CancellationToken cancellationToken) => Task.FromResult(user.Email);
    public Task<bool> GetEmailConfirmedAsync(ApplicationUser user, CancellationToken cancellationToken) => Task.FromResult(user.EmailConfirmed);
    public Task SetEmailConfirmedAsync(ApplicationUser user, bool confirmed, CancellationToken cancellationToken) { user.EmailConfirmed = confirmed; return Task.CompletedTask; }
    public Task<ApplicationUser?> FindByEmailAsync(string normalizedEmail, CancellationToken cancellationToken) => context.Users.SingleOrDefaultAsync(user => user.NormalizedEmail == normalizedEmail, cancellationToken);
    public Task<string?> GetNormalizedEmailAsync(ApplicationUser user, CancellationToken cancellationToken) => Task.FromResult(user.NormalizedEmail);
    public Task SetNormalizedEmailAsync(ApplicationUser user, string? normalizedEmail, CancellationToken cancellationToken) { user.NormalizedEmail = normalizedEmail; return Task.CompletedTask; }
    public async Task AddToRoleAsync(ApplicationUser user, string normalizedRoleName, CancellationToken cancellationToken)
    { var role = await context.Roles.SingleAsync(role => role.NormalizedName == normalizedRoleName, cancellationToken); context.UserRoles.Add(new IdentityUserRole<string> { UserId = user.Id, RoleId = role.Id }); await context.SaveChangesAsync(cancellationToken); }
    public async Task RemoveFromRoleAsync(ApplicationUser user, string normalizedRoleName, CancellationToken cancellationToken)
    { var role = await context.Roles.SingleAsync(role => role.NormalizedName == normalizedRoleName, cancellationToken); var link = await context.UserRoles.SingleAsync(link => link.UserId == user.Id && link.RoleId == role.Id, cancellationToken); context.UserRoles.Remove(link); await context.SaveChangesAsync(cancellationToken); }
    public Task<IList<string>> GetRolesAsync(ApplicationUser user, CancellationToken cancellationToken) => context.UserRoles.Where(link => link.UserId == user.Id).Join(context.Roles, link => link.RoleId, role => role.Id, (_, role) => role.Name!).ToListAsync(cancellationToken).ContinueWith(task => (IList<string>)task.Result, cancellationToken);
    public async Task<bool> IsInRoleAsync(ApplicationUser user, string normalizedRoleName, CancellationToken cancellationToken) => await context.UserRoles.Where(link => link.UserId == user.Id).Join(context.Roles, link => link.RoleId, role => role.Id, (_, role) => role.NormalizedName).AnyAsync(name => name == normalizedRoleName, cancellationToken);
    public Task<IList<ApplicationUser>> GetUsersInRoleAsync(string normalizedRoleName, CancellationToken cancellationToken) => context.UserRoles.Join(context.Roles, link => link.RoleId, role => role.Id, (link, role) => new { link, role }).Where(item => item.role.NormalizedName == normalizedRoleName).Join(context.Users, item => item.link.UserId, user => user.Id, (_, user) => user).ToListAsync(cancellationToken).ContinueWith(task => (IList<ApplicationUser>)task.Result, cancellationToken);
    public Task SetSecurityStampAsync(ApplicationUser user, string stamp, CancellationToken cancellationToken) { user.SecurityStamp = stamp; return Task.CompletedTask; }
    public Task<string?> GetSecurityStampAsync(ApplicationUser user, CancellationToken cancellationToken) => Task.FromResult(user.SecurityStamp);
}
