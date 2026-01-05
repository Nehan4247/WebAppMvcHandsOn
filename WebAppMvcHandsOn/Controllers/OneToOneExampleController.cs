using DAL.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Client;

namespace WebAppMvcHandsOn.Controllers
{
    public class OneToOneExampleController : Controller
    {
        public readonly IOneToOne _obj;
        public OneToOneExampleController(IOneToOne obj)
        {
            _obj = obj;
        }
        public async Task<IActionResult> Users()
        {
            return View(await _obj.GetUserDetails());
        }

        public async Task<IActionResult> UserProfile()
        {
            return View(await _obj.GetUserProfileDetails());
        }
        public async Task<IActionResult> GetBankAccounts()
        {
            return View(await _obj.GetBankAccounts());
        }

        public async Task<IActionResult> GetKycDetails()
        {
            return View(await _obj.GetKYCDetails());
        }
    }
}
