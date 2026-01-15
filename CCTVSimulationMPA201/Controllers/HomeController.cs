using System.Diagnostics;
using System.Threading.Tasks;
using CCTVSimulationMPA201.Contexts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CCTVSimulationMPA201.Controllers
{
    public class HomeController(AppDbContext _context) : Controller
    {
        public async Task<IActionResult> Index()
        {
            var employees = await _context.Employees.Include(x => x.Position).ToListAsync();
            return View(employees);
        }
    }
}
