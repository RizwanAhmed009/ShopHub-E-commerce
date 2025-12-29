using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShopHub.Services.Interfaces;
using ShopHub.DTOs;
using System.Security.Claims;

namespace ShopHub.Controllers
{
    [ApiController]
    [Route("api/orders")]
    [Authorize]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderService _orderService;

        public OrdersController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        [HttpPost]
        public IActionResult PlaceOrder(CreateOrderDto dto)
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            _orderService.PlaceOrder(userId, dto);
            return Ok("Order placed successfully");
        }

        [HttpGet("my-orders")]
        public IActionResult MyOrders()
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            return Ok(_orderService.GetOrdersByUser(userId));
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public IActionResult GetAllOrders()
        {
            return Ok(_orderService.GetAll());
        }
    }
}
