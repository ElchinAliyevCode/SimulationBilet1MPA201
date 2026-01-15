using System.ComponentModel.DataAnnotations;

namespace SimulationBilet1MPA201.ViewModels.EmployeeViewModels;

public class EmployeeCreateVM
{
    [Required]
    public string FullName { get; set; }
    [Required]
    public IFormFile Image { get; set; }
    [Required]
    public int DesignationId { get; set; }
}
