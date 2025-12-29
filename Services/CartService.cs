using ShopHub.DTOs;
using ShopHub.Models;
using ShopHub.Repositories.Interfaces;
using ShopHub.Services.Interfaces;

namespace ShopHub.Services
{
    public class CartService : ICartService
    {
        private readonly ICartRepository _cartRepo;
        private readonly IProductRepository _productRepo;

        public CartService(ICartRepository cartRepo, IProductRepository productRepo)
        {
            _cartRepo = cartRepo;
            _productRepo = productRepo;
        }

        public async Task<IEnumerable<CartItemDto>> GetItemsByUserId(int userId)
        {
            return await _cartRepo.GetItemsByUserId(userId);
        }

        public async Task<CartItemDto> AddItem(int userId, CartItemDto dto)
        {
            var cart = await _cartRepo.GetCartByUserId(userId)
                       ?? await _cartRepo.CreateCart(userId);

            var product = await _productRepo.GetProductById(dto.ProductId)
                          ?? throw new Exception("Product not found");

            dto.UnitPrice = product.Price;

            return await _cartRepo.AddItem(cart.CartId, dto);
        }

        public async Task<CartItemDto> UpdateItem(int userId, CartItemDto dto)
        {
            var cart = await _cartRepo.GetCartByUserId(userId)
                       ?? throw new Exception("Cart not found");

            return await _cartRepo.UpdateItem(cart.CartId, dto);
        }

        public async Task<bool> RemoveItem(int userId, int productId)
        {
            var cart = await _cartRepo.GetCartByUserId(userId);
            if (cart == null) return false;

            return await _cartRepo.RemoveItem(cart.CartId, productId);
        }

        public async Task<bool> ClearCart(int userId)
        {
            return await _cartRepo.ClearCart(userId);
        }
    }
}
