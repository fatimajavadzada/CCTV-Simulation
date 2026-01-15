using System.ComponentModel.DataAnnotations;

namespace CCTVSimulationMPA201.ViewModels.UserViewModels;

public class LoginVM
{
    [Required, EmailAddress]
    public string Email { get; set; }

    [Required, DataType(DataType.Password)]
    public string Password { get; set; }

    public bool IsRemember { get; set; }
}