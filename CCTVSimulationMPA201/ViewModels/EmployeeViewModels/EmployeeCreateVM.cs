using System.ComponentModel.DataAnnotations;

namespace CCTVSimulationMPA201.ViewModels.EmployeeViewModels;

public class EmployeeCreateVM
{
    [Required, MaxLength(256)]
    public string FullName { get; set; }
    [Required]
    public IFormFile ImagePath { get; set; }
    [Required]
    public int PositionId { get; set; }
}