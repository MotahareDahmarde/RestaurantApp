using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Resturant.Data;
using Resturant.Models;
using System.Net.WebSockets;

namespace Resturant.Api
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class OrderApiController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly Repository<Order> _orders;
        private readonly UserManager<ApplicationUser> _userManager;

        public OrderApiController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager
            )
        {
            _context = context;
            _userManager = userManager;
            _orders = new Repository<Order>(context);
        }

        [HttpPost]
        public async Task<IActionResult> PlaceOrder([FromBody] CreateOrderRequest request)
        {
            if (request == null || request.Items == null || !request.Items.Any())
                return BadRequest("Order must contain items.");

            var userId = _userManager.GetUserId(User);

            var order = new Order
            {
                OrderDate = DateTime.UtcNow,
                UserId = userId
            };

            decimal total = 0;

            foreach (var item in request.Items)
            {
                var product = await _context.Products
                    .FirstOrDefaultAsync(p => p.ProductId == item.ProductId);

                if (product == null)
                    return BadRequest($"Product {item.ProductId} not found.");

                var orderItem = new OrderItem
                {
                    ProductId = product.ProductId,
                    Quantity = item.Quantity,
                    Price = product.Price
                };

                total += product.Price * item.Quantity;

                order.OrderItems.Add(orderItem);
            }

            order.TotalAmount = total;

            await _orders.AddAsync(order);

            return CreatedAtAction(nameof(GetOrder), new { id = order.OrderId }, order);
        }

        [HttpGet("my_orders")]
        public async Task<IActionResult> GetMyOrders()
        {
            var userID = _userManager.GetUserId(User);

            var orders = await _orders.GetAllByIdAsync(
                userID,
                "UserId",
                new QueryOptions<Order>
                {
                    Includes = "OrderItems.Product"
                });

            return Ok(orders);
        }
        
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetOrder(int id)
        {
            var userId = _userManager.GetUserId(User);

            var order = await _orders.GetByIdAsync(
                id, 
                new QueryOptions<Order> 
                {
                    Includes = "OrderItems.Product"
                });

            if (order == null || order.UserId != userId)
                return NotFound();

            return Ok(order);
        }
    }

    public class CreateOrderRequest
    {
        public List<CreateOrderItem> Items { get; set; }
    }

    public class CreateOrderItem
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; }
    }
}
