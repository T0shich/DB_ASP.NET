using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using WebApplication1.Data;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    public class EmployeeController : Controller
    {
        private readonly AppDbContext _context;

        public EmployeeController(AppDbContext context)
        {
            _context = context;
        }

        
        private bool IsAdmin()
        {
            var role = HttpContext.Session.GetString("Role");
            return role == "Admin";
        }

        
        public IActionResult Index()
        {
            try
            {
                var employees = _context.Employees.ToList();
                return View(employees);
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Ошибка при загрузке: {ex.Message}";
                return View(new List<Employee>());
            }
        }

        public IActionResult Create()
        {
            if (!IsAdmin())
                return RedirectToAction("Login", "Account");

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Employee employee)
        {
            if (!IsAdmin())
                return RedirectToAction("Login", "Account");

            try
            {
                if (ModelState.IsValid)
                {
                    _context.Employees.Add(employee);
                    _context.SaveChanges();
                    return RedirectToAction("Index");
                }
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Ошибка при создании: {ex.Message}";
            }

            return View(employee);
        }

        public IActionResult Edit(int? id)
        {
            if (!IsAdmin())
                return RedirectToAction("Login", "Account");

            if (id == null)
                return NotFound();

            var employee = _context.Employees.Find(id);
            if (employee == null)
                return NotFound();

            return View(employee);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Employee employee)
        {
            if (!IsAdmin())
                return RedirectToAction("Login", "Account");

            try
            {
                if (id != employee.EmpId)
                    return NotFound();

                if (ModelState.IsValid)
                {
                    var existing = _context.Employees.Find(id);
                    if (existing == null)
                        return NotFound();

                    existing.Name = employee.Name;
                    existing.Position = employee.Position;
                    _context.SaveChanges();

                    return RedirectToAction("Index");
                }
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Ошибка при редактировании: {ex.Message}";
            }

            return View(employee);
        }

        
        public IActionResult Delete(int? id)
        {
            if (!IsAdmin())
                return RedirectToAction("Login", "Account");

            if (id == null)
                return NotFound();

            var employee = _context.Employees.Find(id);
            if (employee == null)
                return NotFound();

            return View(employee);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            if (!IsAdmin())
                return RedirectToAction("Login", "Account");

            var employee = _context.Employees.Find(id);
            if (employee != null)
            {
                _context.Employees.Remove(employee);
                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }

        
        public IActionResult Details(int? id)
        {
            if (id == null)
                return NotFound();

            var employee = _context.Employees.Find(id);
            if (employee == null)
                return NotFound();

            return View(employee);
        }
    }
}
