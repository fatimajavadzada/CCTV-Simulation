using Microsoft.AspNetCore.Mvc;

namespace CCTVSimulationMPA201.Areas.Admin.Controllers;
[Area("Admin")]
public class DashboardController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}
