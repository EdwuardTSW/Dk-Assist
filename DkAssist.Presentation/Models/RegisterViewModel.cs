using System.ComponentModel.DataAnnotations;

namespace DkAssist.Presentation.Models;

public sealed class RegisterViewModel
{
    [Required, StringLength(120)]
    public string NombreNegocio { get; set; } = string.Empty;

    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required, StringLength(100, MinimumLength = 8), DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    [Required, DataType(DataType.Password), Compare(nameof(Password))]
    public string ConfirmPassword { get; set; } = string.Empty;
}
