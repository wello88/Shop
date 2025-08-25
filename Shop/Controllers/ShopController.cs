using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Shop.Data; 
using System.Threading.Tasks;

namespace Shop.Controllers
{
    public class ShopController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ShopController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Shop/Products
        public async Task<IActionResult> Products()
        {
            var products = await _context.Products
                                         .Include(p => p.Category)
                                         .Where(p => p.IsActive)
                                         .ToListAsync();

            return View(products);
        }
    }
}
