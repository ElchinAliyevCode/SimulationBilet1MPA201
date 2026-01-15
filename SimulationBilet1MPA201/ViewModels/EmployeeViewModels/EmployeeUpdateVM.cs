using System.ComponentModel.DataAnnotations;

namespace SimulationBilet1MPA201.ViewModels.EmployeeViewModels;

public class EmployeeUpdateVM
{
    public int Id { get; set; }
    [Required]
    public string FullName { get; set; }
    public IFormFile? Image { get; set; }
    [Required]
    public int DesignationId { get; set; }
}
