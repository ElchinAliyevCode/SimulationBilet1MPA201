using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SimulationBilet1MPA201.Contexts;
using SimulationBilet1MPA201.ViewModels.EmployeeViewModels;

namespace SimulationBilet1MPA201.Controllers;

public class TeamController : Controller
{
    private readonly SimulationDbContext _context;

    public TeamController(SimulationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var employees = await _context.Employees.Select(x => new EmployeeGetVM()
        {
            FullName = x.FullName,
            ImagePath = x.ImagePath,
            DesignationName = x.Designation.Name
        }).ToListAsync();
        return View(employees);
    }
}
