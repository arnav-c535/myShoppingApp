using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using myShoppingApp.Data;
using myShoppingApp.Models;

namespace ShoppingCartApp.Controllers
{
    [Authorize(Roles = "User")]
    public class CartController : Controller
    {

        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public CartController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // ✅ Show cart
        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);

            var cart = await _context.Carts
                .Include(c => c.Items)
                .ThenInclude(i => i.Product)
                .FirstOrDefaultAsync(c => c.UserId == user.Id);

            if (cart == null) cart = new Cart { Items = new List<CartItem>() };

            return View(cart);
        }

        // ✅ Product Details
        [HttpGet]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var product = await _context.Products
                .Include(p => p.Category)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (product == null) return NotFound();

            return View(product); // uses Views/Cart/Details.cshtml
        }


        // ✅ Add product to cart
        [HttpPost]
        public async Task<IActionResult> Add(int productId)
        {
            var user = await _userManager.GetUserAsync(User);
            var product = await _context.Products.FindAsync(productId);
            if (product == null) return NotFound();

            var cart = await _context.Carts
                .Include(c => c.Items)
                .FirstOrDefaultAsync(c => c.UserId == user.Id);

            if (cart == null)
            {
                cart = new Cart { UserId = user.Id, Items = new List<CartItem>() };
                _context.Carts.Add(cart);
            }

            var existingItem = cart.Items.FirstOrDefault(i => i.ProductId == productId);
            if (existingItem != null)
                existingItem.Quantity++;
            else
                cart.Items.Add(new CartItem { ProductId = productId, Quantity = 1 });

            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        // ✅ Update quantity
        [HttpPost]
        public async Task<IActionResult> Update(int itemId, int quantity)
        {
            var item = await _context.CartItems.Include(i => i.Cart).FirstOrDefaultAsync(i => i.Id == itemId);
            if (item == null) return NotFound();

            if (quantity > 0)
                item.Quantity = quantity;
            else
                _context.CartItems.Remove(item);

            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        // ✅ Remove item
        [HttpPost]
        public async Task<IActionResult> Remove(int itemId)
        {
            var item = await _context.CartItems.FindAsync(itemId);
            if (item != null)
            {
                _context.CartItems.Remove(item);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction("Index");
        }

        // ✅ Checkout
        public async Task<IActionResult> Checkout()
        {
            var user = await _userManager.GetUserAsync(User);
            var cart = await _context.Carts.Include(c => c.Items).FirstOrDefaultAsync(c => c.UserId == user.Id);

            if (cart == null || !cart.Items.Any())
            {
                TempData["Message"] = "Your cart is empty!";
                return RedirectToAction("Index");
            }

            // For demo: clear cart after checkout
            _context.CartItems.RemoveRange(cart.Items);
            await _context.SaveChangesAsync();

            TempData["Message"] = "Order placed successfully!";
            return RedirectToAction("Index");
        }
    }
}
