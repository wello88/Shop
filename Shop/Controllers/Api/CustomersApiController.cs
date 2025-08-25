using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Shop.Data;
using Shop.Models;

namespace Shop.Controllers.Api
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomersApiController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public CustomersApiController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: api/customers
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ApplicationUser>>> GetCustomers()
        {
            // Get all users in the "Customer" role
            var customers = await _userManager.GetUsersInRoleAsync("Customer");
            return Ok(customers);
        }

        // GET: api/customers/5
        [HttpGet("{id}")]
        public async Task<ActionResult<ApplicationUser>> GetCustomer(string id)
        {
            var customer = await _userManager.FindByIdAsync(id);
            if (customer == null)
                return NotFound();

            // Ensure user is in "Customer" role
            if (!await _userManager.IsInRoleAsync(customer, "Customer"))
                return Forbid();

            return Ok(customer);
        }

        // POST: api/customers
        [HttpPost]
        public async Task<ActionResult<ApplicationUser>> PostCustomer(ApplicationUser customer, string password)
        {
            var result = await _userManager.CreateAsync(customer, password);
            if (!result.Succeeded)
                return BadRequest(result.Errors);

            await _userManager.AddToRoleAsync(customer, "Customer");
            return CreatedAtAction(nameof(GetCustomer), new { id = customer.Id }, customer);
        }

        // PUT: api/customers/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutCustomer(string id, ApplicationUser customer)
        {
            if (id != customer.Id)
                return BadRequest();

            var existingCustomer = await _userManager.FindByIdAsync(id);
            if (existingCustomer == null)
                return NotFound();

            // Ensure user is in "Customer" role
            if (!await _userManager.IsInRoleAsync(existingCustomer, "Customer"))
                return Forbid();

            // Update allowed fields
            existingCustomer.FullName = customer.FullName;
            existingCustomer.Email = customer.Email;
            existingCustomer.Address = customer.Address;
            existingCustomer.City = customer.City;
            existingCustomer.Country = customer.Country;
            existingCustomer.PhoneNumber = customer.PhoneNumber;

            var result = await _userManager.UpdateAsync(existingCustomer);
            if (!result.Succeeded)
                return BadRequest(result.Errors);

            return NoContent();
        }

        // DELETE: api/customers/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCustomer(string id)
        {
            var customer = await _userManager.FindByIdAsync(id);
            if (customer == null)
                return NotFound();

            // Ensure user is in "Customer" role
            if (!await _userManager.IsInRoleAsync(customer, "Customer"))
                return Forbid();

            var result = await _userManager.DeleteAsync(customer);
            if (!result.Succeeded)
                return BadRequest(result.Errors);

            return NoContent();
        }
    }
}
