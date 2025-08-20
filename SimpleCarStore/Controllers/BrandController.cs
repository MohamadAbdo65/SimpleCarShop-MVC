using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SimpleCarStore.Models;

namespace SimpleCarStore.Controllers
{
    public class BrandController : Controller
    {
        private readonly AppDbContext _context = new AppDbContext();

        public IActionResult Index()
        {
            List<Brand> brands = _context.Brands.ToList();

            return View(brands);
        }

        public IActionResult CarsOfBrand(int id)
        {
            List<Car>? cars = _context.Cars
                .Include(c => c.Brand)
                .Where(c => c.BrandId == id)
                .ToList();

            if(cars == null || !cars.Any())
            {
                return NotFound("No cars found for this brand.");
            }

            return View(cars);
        }
    }
}
