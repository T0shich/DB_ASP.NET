using Microsoft.AspNetCore.Mvc;
using WebApplication1.Data;
using WebApplication1.Models;
using System.Linq;

namespace WebApplication1.Controllers
{
    public class OrderDishController : Controller
    {
        private readonly AppDbContext _context;

        public OrderDishController(AppDbContext context)
        {
            _context = context;
        }

        private bool IsAdmin()
        {
            var role = HttpContext.Session.GetString("Role");
            return role == "Admin";
        }
        public ActionResult Index()
        {
            var orderDishes = _context.OrderDishes
                .Include("Order")
                .Include("Dish")
                .ToList();
            return View(orderDishes);
        }


        public IActionResult Create()
        {
            if (!IsAdmin())
                return RedirectToAction("Login", "Account");
            ViewBag.Dishes = _context.Dishes.ToList();
            ViewBag.Orders = _context.Orders.ToList();
            return View(new OrderDish());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(OrderDish orderDish)
        {
            if (!IsAdmin())
                return RedirectToAction("Login", "Account");
            if (ModelState.IsValid)
            {
                _context.OrderDishes.Add(orderDish);
                _context.SaveChanges();
                return RedirectToAction("Index", new { orderId = orderDish.OrderId });
            }
            ViewBag.Dishes = _context.Dishes.ToList();
            ViewBag.Orders = _context.Orders.ToList();
            return View(orderDish);
        }

        public IActionResult Edit(int orderId, int dishId)
        {
            if (!IsAdmin())
                return RedirectToAction("Login", "Account");
            var orderDish = _context.OrderDishes
                .FirstOrDefault(od => od.OrderId == orderId && od.DishId == dishId);

            if (orderDish == null) return NotFound();

            ViewBag.Dishes = _context.Dishes.ToList();
            ViewBag.Orders = _context.Orders.ToList();
            return View(orderDish);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int orderId, int dishId, OrderDish orderDish)
        {
            if (!IsAdmin())
                return RedirectToAction("Login", "Account");
            if (ModelState.IsValid)
            {
                var existing = _context.OrderDishes
                    .FirstOrDefault(od => od.OrderId == orderId && od.DishId == dishId);

                if (existing == null) return NotFound();

                existing.OrderId = orderDish.OrderId; 
                existing.DishId = orderDish.DishId;   
                existing.Quantity = orderDish.Quantity;
                _context.SaveChanges();
                return RedirectToAction("Index", new { orderId = orderDish.OrderId });
            }

            ViewBag.Dishes = _context.Dishes.ToList();
            ViewBag.Orders = _context.Orders.ToList();
            return View(orderDish);
        }

        public IActionResult Delete(int orderId, int dishId)
        {
            if (!IsAdmin())
                return RedirectToAction("Login", "Account");
            var orderDish = _context.OrderDishes
                .FirstOrDefault(od => od.OrderId == orderId && od.DishId == dishId);

            if (orderDish == null) return NotFound();

            return View(orderDish);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int orderId, int dishId)
        {
            if (!IsAdmin())
                return RedirectToAction("Login", "Account");
            var orderDish = _context.OrderDishes
                .FirstOrDefault(od => od.OrderId == orderId && od.DishId == dishId);

            if (orderDish != null)
            {
                _context.OrderDishes.Remove(orderDish);
                _context.SaveChanges();
            }
            return RedirectToAction("Index", new { orderId = orderDish.OrderId });
        }

       
    }
}
