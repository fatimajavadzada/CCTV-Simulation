using CCTVSimulationMPA201.Models;

namespace CCTVSimulationMPA201.ViewModels.EmployeeViewModels;

public class EmployeeGetVM
{
    public int Id { get; set; }
    public string FullName { get; set; }
    public string ImagePath { get; set; }
    public string PositionName { get; set; }
    public Position? Position { get; set; }
}