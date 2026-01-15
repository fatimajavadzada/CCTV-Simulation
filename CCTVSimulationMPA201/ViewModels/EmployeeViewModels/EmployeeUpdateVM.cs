using System.ComponentModel.DataAnnotations;

namespace CCTVSimulationMPA201.ViewModels.EmployeeViewModels;

public class EmployeeUpdateVM
{
    public int Id { get; set; }
    [Required, MaxLength(256)]
    public string FullName { get; set; }
    public IFormFile? ImagePath { get; set; }
    [Required]
    public int PositionId { get; set; }
}
