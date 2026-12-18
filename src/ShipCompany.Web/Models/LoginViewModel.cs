using System.ComponentModel.DataAnnotations;

namespace ShipCompany.Web.Models;

public sealed class LoginViewModel
{
    [Required]
    [Display(Name = "User name")]
    public string UserName { get; init; } = string.Empty;

    [Required]
    [DataType(DataType.Password)]
    [Display(Name = "Password")]
    public string Password { get; init; } = string.Empty;
}
