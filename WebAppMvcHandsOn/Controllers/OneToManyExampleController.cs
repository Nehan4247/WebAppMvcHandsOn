using DAL.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.Security.Cryptography.Pkcs;

namespace WebAppMvcHandsOn.Controllers
{
    public class OneToManyExampleController : Controller
    {
        public readonly IOneToMany _rep;
        public OneToManyExampleController(IOneToMany obj)
        {
            _rep = obj;
        }

        public async Task<IActionResult> GetCountries() 
        {
            return View(await _rep.GetCountries());
        }

        public async Task<IActionResult> GetStates() 
        {
            return View(await _rep.GetStates());
        }

        
    }

}
