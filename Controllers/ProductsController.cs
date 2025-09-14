using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using myShoppingApp.Data;
using myShoppingApp.Models;
using myShoppingApp.ViewModels;

namespace myShoppingApp.Controllers
{
    [Authorize(Roles = "Admin")]
    public class ProductsController : Controller
    {
            private readonly ApplicationDbContext _db;
            private readonly IWebHostEnvironment _env;

            public ProductsController(ApplicationDbContext db, IWebHostEnvironment env)
            {
                _db = db;
                _env = env;
            }

            // GET: Products
            public async Task<IActionResult> Index()
            {
                var products = await _db.Products.Include(p => p.Category).ToListAsync();
                return View(products);
            }

            // GET: Products/Details/5
            public async Task<IActionResult> Details(int? id)
            {
                if (id == null) return NotFound();

                var product = await _db.Products
                    .Include(p => p.Category)
                    .FirstOrDefaultAsync(m => m.Id == id);

                if (product == null) return NotFound();

                return View(product);
            }

            // GET: Products/Create
            public IActionResult Create()
            {
                ViewBag.Categories = new SelectList(_db.Categories, "Id", "Name");
                return View();
            }

        // POST: Products/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ProductVM product)
        {
            if (ModelState.IsValid)
            {
                Product prod = new Product
                {
                    Name = product.Name,
                    Description = product.Description,
                    Brand = product.Brand,
                    Price = product.Price,
                    CategoryId = product.CategoryId
                };

                if (product.ImageFile != null && product.ImageFile.Length > 0)
                {
                    var uploads = Path.Combine(_env.WebRootPath, "uploads");
                    Directory.CreateDirectory(uploads);

                    var fileName = Guid.NewGuid().ToString() + Path.GetExtension(product.ImageFile.FileName);
                    var filePath = Path.Combine(uploads, fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await product.ImageFile.CopyToAsync(stream);
                    }

                    prod.ImageUrl = "/uploads/" + fileName;
                }


                _db.Add(prod);
                await _db.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Categories = new SelectList(_db.Categories, "Id", "Name", product.CategoryId);
            ViewBag.error = "Invalid data. Please check again.";
            return View(product);
        }


        // GET: Products/Edit/5
        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var product = await _db.Products.FindAsync(id);
            if (product == null) return NotFound();

            var vm = new ProductVM
            {
                Name = product.Name,
                Description = product.Description,
                Brand = product.Brand,
                Price = product.Price,
                CategoryId = product.CategoryId
            };

            ViewBag.Categories = new SelectList(_db.Categories, "Id", "Name", product.CategoryId);
            return View(vm);
        }


        // POST: Products/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ProductVM vm)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Categories = new SelectList(_db.Categories, "Id", "Name", vm.CategoryId);
                return View(vm);
            }

            var product = await _db.Products.FindAsync(id);
            if (product == null) return NotFound();

            // Update fields
            product.Name = vm.Name;
            product.Description = vm.Description;
            product.Brand = vm.Brand;
            product.Price = vm.Price;
            product.CategoryId = vm.CategoryId;

            // If new image is uploaded
            if (vm.ImageFile != null && vm.ImageFile.Length > 0)
            {
                var uploads = Path.Combine(_env.WebRootPath, "uploads");
                Directory.CreateDirectory(uploads);

                var fileName = Guid.NewGuid().ToString() + Path.GetExtension(vm.ImageFile.FileName);
                var filePath = Path.Combine(uploads, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await vm.ImageFile.CopyToAsync(stream);
                }

                product.ImageUrl = "/uploads/" + fileName;
            }

            _db.Update(product);
            await _db.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }


        // GET: Products/Delete/5
        public async Task<IActionResult> Delete(int? id)
            {
                if (id == null) return NotFound();

                var product = await _db.Products
                    .Include(p => p.Category)
                    .FirstOrDefaultAsync(m => m.Id == id);

                if (product == null) return NotFound();

                return View(product);
            }

            // POST: Products/Delete/5
            [HttpPost]
            [ValidateAntiForgeryToken]
            public async Task<IActionResult> DeleteConfirmed(int id)
            {
                var product = await _db.Products.FindAsync(id);
                if (product != null)
                {
                    _db.Products.Remove(product);
                    await _db.SaveChangesAsync();
                }
                return RedirectToAction(nameof(Index));
            }
        }
    }

//    private readonly ApplicationDbContext _db;
//        private readonly IWebHostEnvironment _env;

//        public ProductsController(ApplicationDbContext db, IWebHostEnvironment env) { _db = db; _env = env; }

//        public async Task<IActionResult> Index() => View(await _db.Products.Include(p => p.Category).ToListAsync());

//        public async Task<IActionResult> Create()
//        {
//            ViewBag.Categories = new SelectList(await _db.Categories.ToListAsync(), "Id", "Name");
//            return View();
//        }

//        [HttpPost]
//        public async Task<IActionResult> Create(Product model, IFormFile? imageFile)
//        {

            

//            //if (!ModelState.IsValid)
//            //{
//            //    ViewBag.Categories = new SelectList(await _db.Categories.ToListAsync(), "Id", "Name");
//            //    return View(model);
//            //}

//            //if (imageFile != null && imageFile.Length > 0)
//            //{
//            //    var uploads = Path.Combine(_env.WebRootPath, "images");
//            //    if (!Directory.Exists(uploads)) Directory.CreateDirectory(uploads);
//            //    var fileName = $"{Guid.NewGuid()}{Path.GetExtension(imageFile.FileName)}";
//            //    var filePath = Path.Combine(uploads, fileName);
//            //    using var fs = new FileStream(filePath, FileMode.Create);
//            //    await imageFile.CopyToAsync(fs);
//            //    model.ImageUrl = $"/images/{fileName}";
//            //}

//            //_db.Products.Add(model);
//            //await _db.SaveChangesAsync();
//            return RedirectToAction(nameof(Index));
//        }

//        public async Task<IActionResult> Edit(int id)
//        {
//            var p = await _db.Products.FindAsync(id);
//            if (p == null) return NotFound();
//            ViewBag.Categories = new SelectList(await _db.Categories.ToListAsync(), "Id", "Name", p.CategoryId);
//            return View(p);
//        }

//        [HttpPost]
//        public async Task<IActionResult> Edit(Product model, IFormFile? imageFile)
//        {
//            if (!ModelState.IsValid)
//            {
//                ViewBag.Categories = new SelectList(await _db.Categories.ToListAsync(), "Id", "Name", model.CategoryId);
//                return View(model);
//            }

//            if (imageFile != null && imageFile.Length > 0)
//            {
//                var uploads = Path.Combine(_env.WebRootPath, "images");
//                if (!Directory.Exists(uploads)) Directory.CreateDirectory(uploads);
//                var fileName = $"{Guid.NewGuid()}{Path.GetExtension(imageFile.FileName)}";
//                var filePath = Path.Combine(uploads, fileName);
//                using var fs = new FileStream(filePath, FileMode.Create);
//                await imageFile.CopyToAsync(fs);
//                model.ImageUrl = $"/images/{fileName}";
//            }

//            _db.Products.Update(model);
//            await _db.SaveChangesAsync();
//            return RedirectToAction(nameof(Index));
//        }

//        [HttpPost]
//        public async Task<IActionResult> Delete(int id)
//        {
//            var p = await _db.Products.FindAsync(id);
//            if (p != null) { _db.Products.Remove(p); await _db.SaveChangesAsync(); }
//            return RedirectToAction(nameof(Index));
//        }

//        public async Task<IActionResult> Details(int id) => View(await _db.Products.Include(p => p.Category).FirstOrDefaultAsync(p => p.Id == id));
//    }
//}
