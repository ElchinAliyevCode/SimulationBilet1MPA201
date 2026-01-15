using System.ComponentModel.DataAnnotations;

namespace SimulationBilet1MPA201.ViewModels.DesignationViewModels;

public class DesignationUpdateVM
{
    public int Id { get; set; }
    [Required]
    public string Name { get; set; }
}
