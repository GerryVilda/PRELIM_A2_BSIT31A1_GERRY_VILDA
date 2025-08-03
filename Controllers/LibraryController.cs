using Microsoft.AspNetCore.Mvc;
using PRELIM_A2_BSIT31A1_GERRY_VILDA.Models;

namespace PRELIM_A2_BSIT31A1_GERRY_VILDA.Controllers
{
    public class LibraryController : Controller
    {
        private static Library _library = new Library();

        public IActionResult Index()
        {
            return View(_library);
        }
    }
}
