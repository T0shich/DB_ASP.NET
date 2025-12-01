using WebApplication1.Data;         
using WebApplication1.Models;       
using System.Linq;                  
using Microsoft.AspNetCore.Mvc;


namespace WebApplication1.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;

        public HomeController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            

            return View();
        }
    }
}
