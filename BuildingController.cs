using Microsoft.AspNetCore.Mvc;

namespace CampusRooms.Controllers
{
    public class BuildingController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
