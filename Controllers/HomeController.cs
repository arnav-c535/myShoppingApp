using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using myShoppingApp.Data;
using myShoppingApp.Models;

namespace myShoppingApp.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;

        public HomeController(ApplicationDbContext db, UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager)
        {
            _db = db;
            _userManager = userManager;
            _signInManager = signInManager;
        }

        public async Task<IActionResult> Index()
        {
            // ? If Admin is already logged in ? Redirect to Admin Dashboard
            if (_signInManager.IsSignedIn(User))
            {
                var currentUser = await _userManager.GetUserAsync(User);
                if (currentUser != null && await _userManager.IsInRoleAsync(currentUser, "Admin"))
                {
                    return RedirectToAction("Dashboard", "Admin");
                }
            }

            // ? Otherwise show products to normal users/guests
            var products = await _db.Products.Include(p => p.Category).ToListAsync();
            return View(products);
        }

        public async Task<IActionResult> Products()
        {
            // ? If Admin is already logged in ? Redirect to Admin Dashboard
            if (_signInManager.IsSignedIn(User))
            {
                var currentUser = await _userManager.GetUserAsync(User);
                if (currentUser != null && await _userManager.IsInRoleAsync(currentUser, "Admin"))
                {
                    return RedirectToAction("Dashboard", "Admin");
                }
            }

            // ? Otherwise show products to normal users/guests
            var products = await _db.Products.Include(p => p.Category).ToListAsync();
            return View(products);
        }

        public async Task<IActionResult> Details(int id)
        {
            var product = await _db.Products.Include(p => p.Category).FirstOrDefaultAsync(p => p.Id == id);
            if (product == null) return NotFound();
            return View(product);
        }
    }
}
