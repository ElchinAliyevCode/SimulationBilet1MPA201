using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SimulationBilet1MPA201.Contexts;
using SimulationBilet1MPA201.Helpers;
using SimulationBilet1MPA201.Models;
using SimulationBilet1MPA201.ViewModels.DesignationViewModels;
using SimulationBilet1MPA201.ViewModels.EmployeeViewModels;
using System.Threading.Tasks;

namespace SimulationBilet1MPA201.Areas.Admin.Controllers;
[Area("Admin")]
//[Authorize(Roles ="Admin")]
public class EmployeeController : Controller
{
    private readonly SimulationDbContext _context;
    private readonly IWebHostEnvironment _environment;
    private readonly string _folderPath;
    public EmployeeController(SimulationDbContext context, IWebHostEnvironment environment)
    {
        _context = context;
        _environment = environment;
        _folderPath = Path.Combine(_environment.WebRootPath, "img");
    }

    public async Task<IActionResult> Index()
    {
        var employees = await _context.Employees.Select(x => new EmployeeGetVM()
        {
            Id = x.Id,
            FullName = x.FullName,
            DesignationName = x.Designation.Name,
            ImagePath = x.ImagePath,
        }).ToListAsync();
        return View(employees);
    }

    public async Task<IActionResult> Create()
    {
        await SendDesignationsWithViewBag();
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Create(EmployeeCreateVM vm)
    {
        await SendDesignationsWithViewBag();
        if (!ModelState.IsValid)
        {
            return View(vm);
        }

        var existDesignation = await _context.Designations.AnyAsync(x => x.Id == vm.DesignationId);
        if (!existDesignation)
        {
            return NotFound();
        }

        if (!vm.Image.CheckSize(2))
        {
            ModelState.AddModelError("", "Max 2 mb");
            return View(vm);
        }

        if (!vm.Image.CheckType("image"))
        {
            ModelState.AddModelError("", "Image must be in correct form");
            return View(vm);
        }

        var uniqueFileName = await vm.Image.UploadFileAsync(_folderPath);

        Employee employee = new Employee()
        {
            FullName = vm.FullName,
            ImagePath = uniqueFileName,
            DesignationId = vm.DesignationId,
        };

        await _context.Employees.AddAsync(employee);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Update(int id)
    {
        var employee = await _context.Employees.FindAsync(id);
        if (employee == null)
        {
            return NotFound();
        }

        var vm = new EmployeeUpdateVM()
        {
            Id = employee.Id,
            FullName = employee.FullName,
            DesignationId = employee.DesignationId,
        };

        await SendDesignationsWithViewBag();

        return View(vm);
    }

    [HttpPost]
    public async Task<IActionResult> Update(EmployeeUpdateVM vm)
    {
        await SendDesignationsWithViewBag();
        if (!ModelState.IsValid)
        {
            return View(vm);
        }

        var employee=await _context.Employees.FirstOrDefaultAsync(x=>x.Id== vm.Id);
        if (employee == null)
        {
            return NotFound();
        }

        var existDesignation = await _context.Designations.AnyAsync(x => x.Id == vm.DesignationId);
        if (!existDesignation)
        {
            return NotFound();
        }

        if (!vm.Image?.CheckSize(2)??false)
        {
            ModelState.AddModelError("", "Max 2 mb");
            return View(vm);
        }

        if (!vm.Image?.CheckType("image")??false)
        {
            ModelState.AddModelError("", "Image must be in correct form");
            return View(vm);
        }

        employee.FullName=vm.FullName;
        employee.DesignationId=vm.DesignationId;
        
        if(vm.Image is { })
        {
            var fileName = await vm.Image.UploadFileAsync(_folderPath);

            var deletedPath = Path.Combine(_folderPath, employee.ImagePath);

            FileHelper.DeleteFile(deletedPath);

            employee.ImagePath = fileName;
        }

        _context.Employees.Update(employee);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));

    }

    public async Task<IActionResult> Delete(int id)
    {
        var employee=await _context.Employees.FindAsync(id);
        if (employee == null)
        {
            return NotFound();
        }

        _context.Employees.Remove(employee);
        await _context.SaveChangesAsync();

        var deletedPath=Path.Combine(_folderPath, employee.ImagePath);

        FileHelper.DeleteFile(deletedPath);

        return RedirectToAction(nameof(Index));
    }

    private async Task SendDesignationsWithViewBag()
    {
        var designations = await _context.Designations.ToListAsync();
        ViewBag.Designations = designations;
    }
}
