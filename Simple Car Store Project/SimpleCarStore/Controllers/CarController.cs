using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SimpleCarStore.Models;

namespace SimpleCarStore.Controllers
{
    public class CarController : Controller
    {
        private readonly AppDbContext _context = new AppDbContext();

        public IActionResult Index()
        {
            List<Car> allCars = _context.Cars.OrderBy(c => c.CreatedAt).ToList();

            return View(allCars);
        }

        public IActionResult Details(int id)
        {
            Car? car = _context.Cars
                .Include(c => c.User)
                .FirstOrDefault(c => c.Id == id);
                
            if (car == null)
            {
                return NotFound();
            }
            return View(car);
        }
    }
}
