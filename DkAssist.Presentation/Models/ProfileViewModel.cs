namespace DkAssist.Presentation.Models;

public sealed class ProfileViewModel
{
    public string Email { get; init; } = string.Empty;
    public string Role { get; init; } = string.Empty;
    public string BusinessName { get; init; } = string.Empty;
    public bool IsActive { get; init; }
}
