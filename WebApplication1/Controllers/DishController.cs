using Microsoft.AspNetCore.Mvc;
using WebApplication1.Data;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    public class DishController : Controller
    {
        private readonly AppDbContext _context;

        public DishController(AppDbContext context)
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
            var dishes = _context.Dishes.ToList();
            return View(dishes);
        }

        public IActionResult Create()
        {
            if (!IsAdmin())
                return RedirectToAction("Login", "Account");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Dish dish)
        {
            if (!IsAdmin())
                return RedirectToAction("Login", "Account");
            try
            {
                if (ModelState.IsValid)
                {
                    _context.Dishes.Add(dish);
                    _context.SaveChanges();
                    return RedirectToAction("Index");
                }
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Ошибка: {ex.Message}";
            }
            return View(dish);
        }

        public IActionResult Edit(int? id)
        {
            if (!IsAdmin())
                return RedirectToAction("Login", "Account");
            if (id == null) return NotFound();
            var dish = _context.Dishes.Find(id);
            return View(dish);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Dish dish)
        {
            if (!IsAdmin())
                return RedirectToAction("Login", "Account");
            if (id != dish.DishId) return NotFound();
            try
            {
                if (ModelState.IsValid)
                {
                    var existing = _context.Dishes.Find(id);
                    existing.Name = dish.Name;
                    existing.Price = dish.Price;
                    _context.SaveChanges();
                    return RedirectToAction("Index");
                }
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Ошибка: {ex.Message}";
            }
            return View(dish);
        }

        public IActionResult Delete(int? id)
        {
            if (!IsAdmin())
                return RedirectToAction("Login", "Account");
            if (id == null) return NotFound();
            var dish = _context.Dishes.Find(id);
            return View(dish);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            if (!IsAdmin())
                return RedirectToAction("Login", "Account");
            var dish = _context.Dishes.Find(id);
            if (dish != null)
            {
                _context.Dishes.Remove(dish);
                _context.SaveChanges();
            }
            return RedirectToAction("Index");
        }

        
    }
}
