using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShopHub.Services.Interfaces;
using ShopHub.DTOs;
using System.Security.Claims;

namespace ShopHub.Controllers
{
    [ApiController]
    [Route("api/cart")]
    [Authorize]
    public class CartController : ControllerBase
    {
        private readonly ICartService _cartService;

        public CartController(ICartService cartService)
        {
            _cartService = cartService;
        }

        private int GetUserId()
        {
            return int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        }

        [HttpGet]
        public IActionResult GetMyCart()
        {
            return Ok(_cartService.GetCart(GetUserId()));
        }

        [HttpPost("add")]
        public IActionResult AddToCart(AddToCartDto dto)
        {
            _cartService.AddToCart(GetUserId(), dto);
            return Ok("Item added to cart");
        }

        [HttpPut("update")]
        public IActionResult UpdateQuantity(UpdateCartItemDto dto)
        {
            _cartService.UpdateQuantity(GetUserId(), dto);
            return Ok("Cart updated");
        }

        [HttpDelete("clear")]
        public IActionResult ClearCart()
        {
            _cartService.ClearCart(GetUserId());
            return Ok("Cart cleared");
        }
    }
}
