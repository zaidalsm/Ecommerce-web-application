using FinalProject.Models;
using FinalProject.Models.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace FinalProject.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;
        private static User currentUser = null;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Show products by category
        public async Task<IActionResult> ByCategory(string category)
        {
            if (currentUser == null)
                return NotFound();

            var products = await _context.Products
                .Where(p => p.Category == category)
                .ToListAsync();

            return View(products);
        }

        public IActionResult AddToCart()
        {
            if (currentUser == null)
                return NotFound();

            return View();
        }

        // Add product to cart
        [HttpPost]
        public async Task<IActionResult> AddToCart(int id, int qty = 1, string size = null)
        {
            if (currentUser == null)
                return NotFound();

            var product = await _context.Products.FirstOrDefaultAsync(p => p.Id == id);
            if (product != null)
            {
                var existing = await _context.CartItems
                    .FirstOrDefaultAsync(c => c.ProductId == id && c.Size == size);

                if (existing != null)
                {
                    existing.Quantity += qty;
                }
                else
                {
                    await _context.CartItems.AddAsync(new CartItem
                    {
                        ProductId = product.Id,
                        Name = product.Name,
                        UnitPrice = product.Price,
                        ImageFile = product.ImageFile,
                        Quantity = qty,
                        Size = size
                    });
                }
                await _context.SaveChangesAsync();
            }

            return RedirectToAction("Cart");
        }

        [HttpGet]
        public async Task<IActionResult> RemoveFromCart(int id, string size)
        {
            if (currentUser == null)
                return NotFound();

            var item = await _context.CartItems
                .FirstOrDefaultAsync(c => c.ProductId == id && c.Size == size);

            if (item == null)
                return RedirectToAction("Cart");

            return View(item);
        }

        [HttpPost, ActionName("RemoveFromCart")]
        public async Task<IActionResult> Remove(int id, string size)
        {
            if (currentUser == null)
                return NotFound();

            var item = await _context.CartItems
                .FirstOrDefaultAsync(c => c.ProductId == id && c.Size == size);

            if (item != null)
            {
                _context.CartItems.Remove(item);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction("Cart");
        }

        public IActionResult Main()
        {
            if (currentUser == null)
                return NotFound();
            return View();
        }

        // Show cart
        public async Task<IActionResult> Cart()
        {
            if (currentUser == null)
                return NotFound();

            var cartItems = await _context.CartItems.ToListAsync();

            decimal total = cartItems.Sum(c => c.Subtotal);

            ViewBag.Total = total;
            return View(cartItems);
        }

        // Show checkout form
        public async Task<IActionResult> Checkout()
        {
            if (currentUser == null)
                return NotFound();

            var cartItems = await _context.CartItems.ToListAsync();

            decimal total = cartItems.Sum(c => c.Subtotal);

            var model = new CheckoutModel
            {
                Subtotal = total
            };

            return View(model);
        }

        // Process checkout form submission
        [HttpPost]
        public async Task<IActionResult> Checkout(CheckoutModel model)
        {
            if (currentUser == null)
                return NotFound();

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var cartItems = await _context.CartItems.ToListAsync();

            _context.CartItems.RemoveRange(cartItems);
            await _context.SaveChangesAsync();

            return View("CheckoutComplete", model);
        }

        public IActionResult CheckoutComplete(CheckoutModel model)
        {
            if (currentUser == null)
                return NotFound();

            return View(model);
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(Log_in user)
        {
            if (ModelState.IsValid)
            {
                var existingUser = await _context.Users
                    .FirstOrDefaultAsync(x => x.Email.ToLower() == user.Email.ToLower());

                if (existingUser != null && existingUser.Password == user.Password)
                {
                    currentUser = existingUser;
                    return RedirectToAction("Main");
                }

                ModelState.AddModelError("", "User not exist");
            }
            return View(user);
        }

        [HttpGet]
        public IActionResult SignUp()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> SignUp(User newUser)
        {
            if (ModelState.IsValid)
            {
                var existingUser = await _context.Users
                    .FirstOrDefaultAsync(x => x.Email.ToLower() == newUser.Email.ToLower());

                if (existingUser != null)
                {
                    ModelState.AddModelError("", "User already has an account");
                    return View(newUser);
                }

                if (newUser.Password.Length < 6)
                {
                    ModelState.AddModelError("", "Password must consist of at least 6 characters");
                    return View(newUser);
                }

                await _context.Users.AddAsync(newUser);
                await _context.SaveChangesAsync();

                return RedirectToAction("Login");
            }
            return View(newUser);
        }

        public async Task<IActionResult> TShirts()
        {
            if (currentUser == null)
                return NotFound();

            var products = await _context.Products
                .Where(p => p.Category == "TShirt")
                .ToListAsync();

            return View("AddToCart", products);
        }

        public async Task<IActionResult> ToteBags()
        {
            if (currentUser == null)
                return NotFound();

            var products = await _context.Products
                .Where(p => p.Category == "Tote")
                .ToListAsync();

            return View("AddToCart", products);
        }

        public async Task<IActionResult> Stickers()
        {
            if (currentUser == null)
                return NotFound();

            var products = await _context.Products
                .Where(p => p.Category == "Sticker")
                .ToListAsync();

            return View("AddToCart", products);
        }

        public async Task<IActionResult> InstantDelivery()
        {
            if (currentUser == null)
                return NotFound();

            var products = await _context.Products
                .Where(p => p.Category == "Instant")
                .ToListAsync();

            return View("AddToCart", products);
        }
    }
}
