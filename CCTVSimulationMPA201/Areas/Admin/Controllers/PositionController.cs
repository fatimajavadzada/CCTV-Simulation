using CCTVSimulationMPA201.Contexts;
using CCTVSimulationMPA201.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CCTVSimulationMPA201.Areas.Admin.Controllers;
[Area("Admin")]
public class PositionController(AppDbContext _context) : Controller
{
    public async Task<IActionResult> Index()
    {
        var positions = await _context.Positions.ToListAsync();
        return View(positions);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Create(Position position)
    {
        if (!ModelState.IsValid)
        {
            return View(position);
        }

        Position newPosition = new Position()
        {
            Id = position.Id,
            Name = position.Name
        };

        await _context.Positions.AddAsync(newPosition);
        await _context.SaveChangesAsync();

        return RedirectToAction("Index");
    }

    [HttpGet]
    public async Task<IActionResult> Update(int id)
    {
        var position = await _context.Positions.FindAsync(id);

        if (position is null)
        {
            return NotFound();
        }

        return View(position);
    }

    [HttpPost]
    public async Task<IActionResult> Update(Position position)
    {
        if (!ModelState.IsValid)
        {
            return View(position);
        }

        var existPosition = await _context.Positions.FirstOrDefaultAsync(x => x.Id == position.Id);

        if (existPosition is null)
        {
            return NotFound();
        }

        existPosition.Name = position.Name;

        _context.Positions.Update(existPosition);
        await _context.SaveChangesAsync();

        return RedirectToAction("Index");
    }

    public async Task<IActionResult> Delete(int id)
    {
        var position = await _context.Positions.FindAsync(id);

        if (position is null)
        {
            return NotFound();
        }

        _context.Positions.Remove(position);
        await _context.SaveChangesAsync();

        return RedirectToAction("Index");
    }
}
