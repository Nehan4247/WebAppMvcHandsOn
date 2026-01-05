using Microsoft.AspNetCore.Mvc;

namespace WebAppMvcHandsOn.Controllers
{
    [Route("MyContoller/[action]")]
    public class PracticeRoutingController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}

