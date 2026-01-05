using DAL.Interfaces;
using DAL.Models;
using Microsoft.AspNetCore.Mvc;

namespace WebAppMvcHandsOn.Controllers
{
    [SetSession]
    public class EmployeeController : Controller
    {
        public readonly IEmpRepo _rep;

        public EmployeeController(IEmpRepo rep)

        {

            _rep = rep;

        }

        [HttpGet]
        public IActionResult AddEmp()
        {
            return View();   // View Add
        }

        [HttpPost]
        public async Task<IActionResult> AddEmp(Employee obj)
        {
            if (obj == null)
            {
                return BadRequest();
            }
            await _rep.AddEmp(obj);
            return RedirectToAction("GetEmployeeList");
        }
        
        [HttpGet]
        public async Task<IActionResult> GetEmployeeList()
        {
            var data = await _rep.GetEmployeeList();
            return View(data);
        }
        [HttpGet]
        public async Task<IActionResult> GetEmployeeById(int id)
        {
            var data = await _rep.GetEmployeeById(id);
            return View(data);
        }
        [HttpGet]
        public async Task<IActionResult> DeleteEmployee(int id)
        {
            var emp = await _rep.GetEmployeeById(id);

            if (emp == null)
            {
                return RedirectToAction("GetEmployeeList");
            }

            return View(emp);
        }
        
        [HttpPost]
        public async Task<IActionResult> DeleteEmployee(Employee obj)
        {
            if (obj == null)
            {
                return BadRequest();
            }
            await _rep.DeleteEmployee(obj.EId);
            return RedirectToAction("GetEmployeeList");
        }

        [HttpGet]
        public async Task<IActionResult> UpdateEmployee(int id)
        {
            var data = await _rep.GetEmployeeById(id);
            return View(data);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateEmployee(Employee obj)
        {
            if (obj == null)
            {
                return BadRequest();
            }
            await _rep.UpdateEmployee(obj);
            return RedirectToAction("GetEmployeeList");
        }

    }
}
