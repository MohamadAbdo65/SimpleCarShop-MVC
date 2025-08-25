using AliBaba_Academy.Models.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AliBaba_Academy.Controllers
{
    public class InstructorController : Controller
    {
        private readonly AppDbContext _context = new AppDbContext();
                
        public IActionResult Index()
        {
            var instructors = _context.Instructors
                .Include(i => i.Course)
                .Include(i => i.Department)
                .ToList();

            return View(instructors);
        }

        public IActionResult Details(int Id)
        {
            var instructor = _context.Instructors
                .Include(i => i.Course)
                .Include(i => i.Department)
                .FirstOrDefault(i => i.Id == Id);

            if(instructor == null)
                return NotFound();

            return View(instructor);
        }
    }
}
