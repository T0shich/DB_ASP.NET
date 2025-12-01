using Microsoft.AspNetCore.Mvc;
using WebApplication1.Data;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    public class OrderController : Controller
    {
        private readonly AppDbContext _context;

        public OrderController(AppDbContext context)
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
            var orders = _context.Orders
                .Include("Employee")
                .ToList();
            return View(orders);
        }

        public IActionResult Create()
        {
            if (!IsAdmin())
                return RedirectToAction("Login", "Account");
            ViewBag.Employees = _context.Employees.ToList();

            var order = new Order
            {
                OrderDate = DateTime.Now 
            };

            return View(order); 
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Order order)
        {
            if (!IsAdmin())
                return RedirectToAction("Login", "Account");
            try
            {
                if (ModelState.IsValid)
                {
                    _context.Orders.Add(order);
                    _context.SaveChanges();
                    return RedirectToAction("Index");
                }
                
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Ошибка: {ex.Message}";
            }
            ViewBag.Employees = _context.Employees.ToList();
            return View(order);
        }

        public IActionResult Edit(int? id)
        {
            if (!IsAdmin())
                return RedirectToAction("Login", "Account");
            if (id == null) return NotFound();
            var order = _context.Orders.Find(id);
            if (order == null) return NotFound();
            ViewBag.Employees = _context.Employees.ToList();
            return View(order);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Order order)
        {
            if (!IsAdmin())
                return RedirectToAction("Login", "Account");
            if (id != order.Id) return NotFound();
            try
            {
                if (ModelState.IsValid)
                {
                    var existing = _context.Orders.Find(id);
                    existing.OrderDate = order.OrderDate;
                    existing.CustomerName = order.CustomerName;
                    existing.EmployeeId = order.EmployeeId;
                    _context.SaveChanges();
                    return RedirectToAction("Index");
                }
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Ошибка: {ex.Message}";
            }
            ViewBag.Employees = _context.Employees.ToList();
            return View(order);
        }

        public IActionResult Delete(int? id)
        {
            if (!IsAdmin())
                return RedirectToAction("Login", "Account");
            if (id == null) return NotFound();
            var order = _context.Orders.Find(id);
            if (order == null) return NotFound();
            return View(order);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            if (!IsAdmin())
                return RedirectToAction("Login", "Account");
            var order = _context.Orders.Find(id);
            if (order != null)
            {
                _context.Orders.Remove(order);
                _context.SaveChanges();
            }
            return RedirectToAction("Index");
        }

    }
}
