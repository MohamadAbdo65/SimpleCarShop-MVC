using Microsoft.AspNetCore.Mvc;
using SimpleCarStore.Models;

namespace SimpleCarStore.Controllers
{
    public class UserController : Controller
    {
        private readonly AppDbContext _context = new AppDbContext();

        public IActionResult Index()
        {
            List<User> allUsers = _context.Users.ToList();

            return View(allUsers);
        }

        public IActionResult Details(int id)
        {
            User? user = _context.Users.Find(id);

            if (user == null)
            {
                return NotFound();
            }

            return View(user);
        }
    }
}
