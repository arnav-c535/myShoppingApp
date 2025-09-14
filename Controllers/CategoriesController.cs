using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using myShoppingApp.Data;
using myShoppingApp.Models;

namespace myShoppingApp.Controllers
{
    [Authorize(Roles = "Admin")]
    public class CategoriesController : Controller
    {
        private readonly ApplicationDbContext _db;
        public CategoriesController(ApplicationDbContext db) { _db = db; }

        public async Task<IActionResult> Index() => View(await _db.Categories.ToListAsync());

        public IActionResult Create() => View();

        [HttpPost]
        public async Task<IActionResult> Create(Category cat)
        {
            if (!ModelState.IsValid) return View(cat);
            _db.Categories.Add(cat);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id) => View(await _db.Categories.FindAsync(id));

        [HttpPost]
        public async Task<IActionResult> Edit(Category cat)
        {
            if (!ModelState.IsValid) return View(cat);
            _db.Categories.Update(cat);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id) => View(await _db.Categories.FindAsync(id));

        [HttpPost]
        public async Task<IActionResult> DeleteC(int id)
        {
            var c = await _db.Categories.FindAsync(id);
            if (c != null) { _db.Categories.Remove(c); await _db.SaveChangesAsync(); }
            return RedirectToAction(nameof(Index));
        }
    }
}
