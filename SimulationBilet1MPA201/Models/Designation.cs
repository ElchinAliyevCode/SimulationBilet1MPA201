namespace SimulationBilet1MPA201.Models;

public class Designation
{
    public int Id { get; set; }
    public string Name { get; set; }
    public ICollection<Employee> Employees { get; set; }
}
