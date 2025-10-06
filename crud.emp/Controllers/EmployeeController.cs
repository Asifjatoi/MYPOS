using crud.emp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace crud.emp.Controllers
{
    public class EmployeeController : Controller
    {
        private readonly employeeDbContext db;
        public EmployeeController(employeeDbContext context) 
        { 
            this.db = context;  
        }
        public async Task <IActionResult> Index()
        {
            var employee = await db.employees.ToListAsync();
            TempData["data"]=( "TOTAL EMPLOYEE" + "   " + employee.Count);
            return View(employee);
        }
        public async Task<IActionResult> create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> create(employee obj)
        {
          
            if (ModelState.IsValid)
            {
                db.Add(obj);
                await db.SaveChangesAsync();
                TempData["SuccessMessage"] = "Employee Added Successfully";
                return RedirectToAction("Index");
            }
            return View(obj);
        }
        public async Task<IActionResult> Edit(int id)
        {
            var employee = await db.employees.FindAsync(id);
            if(employee == null)
            {
                return NotFound();
            }
            return View(employee);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(int id , employee obj)
        {
            if (id != obj.Emp_id)
            {
                return NotFound();
            }
            if (ModelState.IsValid)
            {
              db.Update(obj);
                await db.SaveChangesAsync();
                TempData["SuccessMessage"] = "Employee updated Successfully";
                return RedirectToAction("Index");
            }

            return View(obj);
        }
        public async Task<IActionResult> Details(int id)
        {
            var employee = await db.employees.FindAsync(id);
            if (employee == null)
            {
                return NotFound();
            }

            return View();
        }
        public async Task<IActionResult> Delete(int id)
        {
            var employee = await db.employees.FindAsync(id);
            if (employee!= null)
            {
               db.employees.Remove(employee);
                await db.SaveChangesAsync();
                TempData["SuccessMessage"] = "Employee Deleted Successfully";
            }
            else
            {
                TempData["ErrorMessage"] = "Employee Not found";
            }
            return RedirectToAction("Index");
        }
    }
}
