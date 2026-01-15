namespace SimulationBilet1MPA201.Models;

public class Employee
{
    public int Id { get; set; }
    public string FullName { get; set; }
    public string ImagePath { get; set; }
    public Designation Designation { get; set; }
    public int DesignationId { get; set; }
}
