using DAL.Interfaces;
using DAL.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Client;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages.Manage;
using NuGet.Protocol;
using System.Runtime.CompilerServices;
using System.Runtime.Remoting;

namespace WebAppMvcHandsOn.Controllers
{
    
    public class ActionController : Controller
    {
        public readonly ILoginRepo _rep;

        public ActionController(ILoginRepo rep)
        {
            _rep = rep;
        }
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(LoginModel obj)
        {
           

            if (obj == null)
            {
                return View();
            }

            bool res = _rep.AuthenticateUser(obj);
            if (res)
            {
                HttpContext.Session.SetString("UserEmail", obj.Email);
                HttpContext.Session.SetString("Logintime",DateTime.Now.ToLongTimeString());
                return RedirectToAction("HomePage");
                
            }
            else
            {
                
                TempData["res"] = "Email or password is incorrect";
                return View();
            }    
        }

        //[SetSession]
        [HttpGet]
        public IActionResult Homepage() 
        {
            ViewBag.email = HttpContext.Session.GetString("UserEmail");
            ViewBag.logtime = HttpContext.Session.GetString("Logintime");
            return View();
        }

        [HttpGet]
        public IActionResult Validation_Ex() 
        {
            return View();
        }

        [HttpPost]
        public IActionResult Validation_Ex(Movies obj)
        {
            if (ModelState.IsValid)
            {
                TempData["res"] = "All Good";
            }
            else
            {
                TempData["res"] = "Data Required";
            }
            return View();
        }

        [HttpGet]
        public IActionResult Launch_x() 
        {
            string str = null;
            TempData["res"] = str.Length;
            
            return View();
        }

        public IActionResult UseAdminLayOut()
        {
            return View();
        }

        [HttpGet]
        public IActionResult DataAnnotations()
        {
            return View();
        }
 
        [HttpPost]
        public IActionResult DataAnnotations(ValidateModel obj)
        {
            if (ModelState.IsValid) {
                return View();
            }
            return View();
        }


        [HttpGet]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }

        public IActionResult GetUser()
        {
            return View();

        }

        public IActionResult GoToGoogle()
        {
            return Redirect("https://google.com");
        }

        public IActionResult Message()
        {
            return Content("Hello World!");
        }
        [HttpGet]
        public IActionResult Download()
        {
            string filePath = @"D:\Mine\Mine.txt";

            if (!System.IO.File.Exists(filePath))
            {
                return NotFound("File not found");
            }

            byte[] fileBytes = System.IO.File.ReadAllBytes(filePath);

            return File(
                fileBytes,
                "text/plain",
                "JSTopics.txt"
            );
        }



    }
}
