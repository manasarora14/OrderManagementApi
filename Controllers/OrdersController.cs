using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OrderManagementApi.Data;
using OrderManagementApi.Models;

namespace OrderManagementApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class OrdersController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public OrdersController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetMyOrders()
        {
            var userName = User.Identity?.Name;
            if (userName == null)
            {
                return Unauthorized();
            }

            var orders = await _context.Orders
                .Where(o => o.UserName == userName)
                .ToListAsync();

            return Ok(orders);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetOrder(int id)
        {
            var userName = User.Identity?.Name;
            if (userName == null)
            {
                return Unauthorized();
            }

            var order = await _context.Orders.FirstOrDefaultAsync(o => o.Id == id && o.UserName == userName);
            if (order == null)
            {
                return NotFound();
            }

            return Ok(order);
        }

        [HttpPost]
        public async Task<IActionResult> CreateOrder(Order order)
        {
            var userName = User.Identity?.Name;
            if (userName == null)
            {
                return Unauthorized();
            }

            order.UserName = userName;
            order.TotalAmount = order.Quantity * order.UnitPrice;

            _context.Orders.Add(order);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetOrder), new { id = order.Id }, order);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateOrder(int id, Order updatedOrder)
        {
            var userName = User.Identity?.Name;
            if (userName == null)
            {
                return Unauthorized();
            }

            var order = await _context.Orders.FirstOrDefaultAsync(o => o.Id == id && o.UserName == userName);
            if (order == null)
            {
                return NotFound();
            }

            order.ProductName = updatedOrder.ProductName;
            order.Quantity = updatedOrder.Quantity;
            order.UnitPrice = updatedOrder.UnitPrice;
            order.TotalAmount = updatedOrder.Quantity * updatedOrder.UnitPrice;

            await _context.SaveChangesAsync();

            return Ok(order);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteOrder(int id)
        {
            var userName = User.Identity?.Name;
            if (userName == null)
            {
                return Unauthorized();
            }

            var order = await _context.Orders.FirstOrDefaultAsync(o => o.Id == id && o.UserName == userName);
            if (order == null)
            {
                return NotFound();
            }

            _context.Orders.Remove(order);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
