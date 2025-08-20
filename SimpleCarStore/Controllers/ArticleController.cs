using Microsoft.AspNetCore.Mvc;
using SimpleCarStore.Models;

namespace SimpleCarStore.Controllers
{
    public class ArticleController : Controller
    {
        private readonly AppDbContext _context = new AppDbContext();

        public IActionResult Index()
        {
            List<Article> articles = _context.Articles
                .OrderByDescending(a => a.CreatedAt)
                .ToList();

            return View(articles);
        }
    }
}
