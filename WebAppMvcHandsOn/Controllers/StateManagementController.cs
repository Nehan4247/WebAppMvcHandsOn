using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Infrastructure;

namespace WebAppMvcHandsOn.Controllers
{
    public class MyData
    {
        public int Id { get; set; } 
        public string? Name { get; set; }
    }
    public class StateManagementController : Controller
    {
            public IActionResult From()
            {
                ViewBag.res = "data from viewbag "; // retrive data only to its corresponding action and view 
                ViewData["vd"] = "data from viewdata";
                TempData["res"] = "data from tempdata";
            //return View();
                return RedirectToAction("To");
        }

        public IActionResult To() { 
            return View();
        }

        public IActionResult Another()
        {
            return View();
        }

        public IActionResult GetData()
        {
            IList<MyData> obj = new List<MyData>()
            {
                new MyData(){ Id=1, Name="Nehan"},
                new MyData(){ Id=2,Name="Ravi"}
            };


            ViewBag.res = obj;
            ViewData["data"] = obj;
            return View();
        }

        public IActionResult First() 
        { 
            TempData["Message"] = "Hello User";
            return RedirectToAction("Second");
        }  
         
        public IActionResult Second() 
        {
            ViewBag.res = TempData["Message"];
            TempData.Keep("Message");
            return View();
        }


        [HttpGet]
        public IActionResult GetDataIntoSession()
        {
            
            return View();
        }
    }
}
   