using System.ComponentModel.DataAnnotations;

namespace SimulationBilet1MPA201.ViewModels.DesignationViewModels;

public class DesignationCreateVM
{
    [Required]
    public string Name { get; set; }
}
