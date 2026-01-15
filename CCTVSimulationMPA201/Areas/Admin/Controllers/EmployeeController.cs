using CCTVSimulationMPA201.Contexts;
using CCTVSimulationMPA201.Helpers;
using CCTVSimulationMPA201.Models;
using CCTVSimulationMPA201.ViewModels.EmployeeViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CCTVSimulationMPA201.Areas.Admin.Controllers;
[Area("Admin")]
//[Authorize(Roles = "Admin")]
public class EmployeeController(AppDbContext _context, IWebHostEnvironment _environment) : Controller
{
    public async Task<IActionResult> Index()
    {
        var employees = await _context.Employees.Select(x => new EmployeeGetVM()
        {
            Id = x.Id,
            FullName = x.FullName,
            ImagePath = x.ImagePath,
            PositionName = x.Position.Name
        }).ToListAsync();
        return View(employees);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        await SendPositionItemsWithViewBag();

        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Create(EmployeeCreateVM vm)
    {
        await SendPositionItemsWithViewBag();

        if (!ModelState.IsValid)
        {
            return View(vm);
        }

        var existPosition = await _context.Positions.FindAsync(vm.PositionId);

        if (existPosition is null)
        {
            return NotFound();
        }

        if (!vm.ImagePath.CheckFileSize(2))
        {
            ModelState.AddModelError("ImagePath", "Image size must be less than 2MB!");
            return View(vm);
        }

        if (!vm.ImagePath.CheckFileType("image"))
        {
            ModelState.AddModelError("ImagePath", "File type must be IMAGE!");
            return View(vm);
        }

        string folderPath = Path.Combine(_environment.WebRootPath, "assets", "img");
        string imageName = vm.ImagePath.SaveFile(folderPath);


        Employee employee = new()
        {
            FullName = vm.FullName,
            PositionId = vm.PositionId,
            ImagePath = imageName
        };

        await _context.Employees.AddAsync(employee);
        await _context.SaveChangesAsync();

        return RedirectToAction("Index");
    }

    [HttpGet]
    public async Task<IActionResult> Update(int id)
    {
        await SendPositionItemsWithViewBag();

        var existEmployee = await _context.Employees.Include(x => x.Position).FirstOrDefaultAsync(x => x.Id == id);

        if (existEmployee is null)
        {
            return NotFound();
        }

        EmployeeUpdateVM employee = new()
        {
            FullName = existEmployee.FullName,
            PositionId = existEmployee.PositionId
        };

        return View(employee);
    }

    [HttpPost]
    public async Task<IActionResult> Update(EmployeeUpdateVM vm)
    {
        await SendPositionItemsWithViewBag();

        if (!ModelState.IsValid)
        {
            return View(vm);
        }

        var existPosition = await _context.Positions.AnyAsync(x => x.Id == vm.PositionId);

        if (existPosition == false)
        {
            ModelState.AddModelError("PositionId", "Position is not found!");
            return View(vm);
        }

        var existEmployee = await _context.Employees.FindAsync(vm.Id);

        if (existEmployee is null)
        {
            return BadRequest();
        }

        if (!vm.ImagePath?.CheckFileSize(2) ?? false)
        {
            ModelState.AddModelError("ImagePath", "Image size must be less than 2MB!");
            return View(vm);
        }

        if (!vm.ImagePath?.CheckFileType("image") ?? false)
        {
            ModelState.AddModelError("ImagePath", "File type must be IMAGE!");
            return View(vm);
        }

        existEmployee.Id = vm.Id;
        existEmployee.FullName = vm.FullName;
        existEmployee.PositionId = vm.PositionId;

        string folderPath = Path.Combine(_environment.WebRootPath, "assets", "img");

        if (vm.ImagePath is { })
        {
            string imageName = vm.ImagePath.SaveFile(folderPath);

            if (System.IO.File.Exists(Path.Combine(folderPath, existEmployee.ImagePath)))
            {
                System.IO.File.Delete(Path.Combine(folderPath, existEmployee.ImagePath));
            }

            existEmployee.ImagePath = imageName;
        }

        _context.Employees.Update(existEmployee);
        await _context.SaveChangesAsync();

        return RedirectToAction("Index");
    }

    public async Task<IActionResult> Delete(int id)
    {
        var existEmployee = await _context.Employees.FindAsync(id);

        if (existEmployee is null)
        {
            return NotFound();
        }

        _context.Employees.Remove(existEmployee);
        await _context.SaveChangesAsync();

        string folderPath = Path.Combine(_environment.WebRootPath, "assets", "img");

        if (System.IO.File.Exists(Path.Combine(folderPath, existEmployee.ImagePath)))
        {
            System.IO.File.Delete(Path.Combine(folderPath, existEmployee.ImagePath));
        }

        return RedirectToAction("Index");
    }

    private async Task SendPositionItemsWithViewBag()
    {
        var positions = await _context.Positions.ToListAsync();
        ViewBag.Positions = positions;
    }
}
