using System.ComponentModel.DataAnnotations;

namespace PersonalFinanceDashboard.ViewModels.Profile;

public class ProfileViewModel
{
    [Required, StringLength(50)]
    public string FirstName { get; set; } = string.Empty;

    [Required, StringLength(50)]
    public string LastName { get; set; } = string.Empty;

    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;

    public DateTime RegisteredAtUtc { get; set; }
}
