using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Shop.Data;
using Shop.Models;

namespace Shop.Areas.Admin.Controllers
{
    [Authorize(Roles = "Admin")]
    public class CustomerController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public CustomerController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: Customer
        public async Task<IActionResult> Index()
        {
            var customers = await _userManager.Users
                .Where(u => _userManager.IsInRoleAsync(u, "Customer").Result)
                .ToListAsync();
            return View(customers);
        }

        // GET: Customer/Details/5
        public async Task<IActionResult> Details(string id)
        {
            if (id == null) return NotFound();
            var customer = await _userManager.Users.FirstOrDefaultAsync(u => u.Id == id);
            if (customer == null) return NotFound();
            return View(customer);
        }

        // GET: Customer/Edit/5
        public async Task<IActionResult> Edit(string id)
        {
            if (id == null) return NotFound();
            var customer = await _userManager.Users.FirstOrDefaultAsync(u => u.Id == id);
            if (customer == null) return NotFound();
            return View(customer);
        }

        // POST: Customer/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, [Bind("Id,FullName,Email,Address,City,Country,PhoneNumber")] ApplicationUser customer)
        {
            if (id != customer.Id) return NotFound();

            var existingCustomer = await _userManager.Users.FirstOrDefaultAsync(u => u.Id == id);
            if (existingCustomer == null) return NotFound();

            // Update allowed fields
            existingCustomer.FullName = customer.FullName;
            existingCustomer.Email = customer.Email;
            existingCustomer.Address = customer.Address;
            existingCustomer.City = customer.City;
            existingCustomer.Country = customer.Country;
            existingCustomer.PhoneNumber = customer.PhoneNumber;

            try
            {
                _context.Update(existingCustomer);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError("", "Unable to save changes. Try again.");
            }

            return View(existingCustomer);
        }

        // GET: Customer/Delete/5
        public async Task<IActionResult> Delete(string id)
        {
            if (id == null) return NotFound();
            var customer = await _userManager.Users.FirstOrDefaultAsync(u => u.Id == id);
            if (customer == null) return NotFound();
            return View(customer);
        }

        // POST: Customer/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            var customer = await _userManager.Users.FirstOrDefaultAsync(u => u.Id == id);
            if (customer == null) return NotFound();

            _context.Users.Remove(customer);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}