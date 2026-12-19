using System.ComponentModel.DataAnnotations;

namespace ShipCompany.Web.Models;

public sealed class SignUpViewModel
{
    [Required]
    [StringLength(50)]
    [Display(Name = "User name")]
    public string UserName { get; init; } = string.Empty;

    [Required]
    [EmailAddress]
    [StringLength(120)]
    [Display(Name = "Email")]
    public string Email { get; init; } = string.Empty;

    [Required]
    [DataType(DataType.Password)]
    [StringLength(100, MinimumLength = 10)]
    [Display(Name = "Password")]
    public string Password { get; init; } = string.Empty;

    [Required]
    [DataType(DataType.Password)]
    [Compare(nameof(Password))]
    [Display(Name = "Confirm password")]
    public string ConfirmPassword { get; init; } = string.Empty;

    [Required]
    [Display(Name = "Account type")]
    public string AccountType { get; init; } = "customer";

    [Display(Name = "Admin access code")]
    public string? AdminAccessCode { get; init; }
}
