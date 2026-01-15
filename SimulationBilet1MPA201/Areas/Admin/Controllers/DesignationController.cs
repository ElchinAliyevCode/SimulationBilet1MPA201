using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SimulationBilet1MPA201.Contexts;
using SimulationBilet1MPA201.Models;
using SimulationBilet1MPA201.ViewModels.DesignationViewModels;
using System.Threading.Tasks;

namespace SimulationBilet1MPA201.Areas.Admin.Controllers;
[Area("Admin")]
//[Authorize(Roles ="Admin")]
public class DesignationController : Controller
{
    private readonly SimulationDbContext _context;

    public DesignationController(SimulationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var designations = await _context.Designations.Select(x => new DesignationGetVM()
        {
            Id = x.Id,
            Name = x.Name,
        }).ToListAsync();
        return View(designations);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Create(DesignationCreateVM vm)
    {
        if (!ModelState.IsValid)
        {
            return View(vm);
        }

        var designation = new Designation()
        {
            Name = vm.Name
        };

        await _context.Designations.AddAsync(designation);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));

    }

    public async Task<IActionResult> Update(int id)
    {
        var designation = await _context.Designations.FindAsync(id);
        if (designation == null)
        {
            return NotFound();
        }

        DesignationUpdateVM vm = new DesignationUpdateVM()
        {
            Id = designation.Id,
            Name = designation.Name,
        };
        return View(vm);
    }

    [HttpPost]
    public async Task<IActionResult> Update(DesignationUpdateVM vm)
    {
        if (!ModelState.IsValid)
        {
            return View(vm);
        }

        var designation=await _context.Designations.FirstOrDefaultAsync(x=>x.Id==vm.Id);
        if(designation == null)
        {
            return NotFound();
        }

        designation.Name = vm.Name;

        _context.Designations.Update(designation);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
        
    }

    public async Task<IActionResult> Delete(int id)
    {
        var designation = await _context.Designations.FindAsync(id);
        if (designation == null)
        {
            return NotFound();
        }

        _context.Designations.Remove(designation);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}
