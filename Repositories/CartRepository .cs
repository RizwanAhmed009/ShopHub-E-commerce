using Microsoft.EntityFrameworkCore;
using ShopHub.Data;
using ShopHub.DTOs;
using ShopHub.Models;
using ShopHub.Repositories.Interfaces;

namespace ShopHub.Repositories
{
    public class CartRepository : ICartRepository
    {
        private readonly ShopHubContext _context;

        public CartRepository(ShopHubContext context)
        {
            _context = context;
        }

        public async Task<Cart> CreateCart(int userId)
        {
            var cart = new Cart { UserId = userId };
            _context.Carts.Add(cart);
            await _context.SaveChangesAsync();
            return cart;
        }

        public async Task<bool> ClearCart(int userId)
        {
            var cart = await _context.Carts.Include(c => c.CartItems)
                                           .FirstOrDefaultAsync(c => c.UserId == userId);
            if (cart == null) return false;

            _context.CartItems.RemoveRange(cart.CartItems);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<Cart?> GetCartByUserId(int userId)
        {
            return await _context.Carts.Include(c => c.CartItems)
                                       .ThenInclude(ci => ci.Product)
                                       .FirstOrDefaultAsync(c => c.UserId == userId);
        }

        public async Task<IEnumerable<CartItemDto>> GetItemsByUserId(int userId)
        {
            var cart = await GetCartByUserId(userId);
            if (cart == null) return new List<CartItemDto>();

            return cart.CartItems.Select(ci => new CartItemDto
            {
                ProductId = ci.ProductId,
                ProductName = ci.Product.Name,
                Quantity = ci.Quantity,
                UnitPrice = ci.UnitPrice
            });
        }

        public async Task<CartItemDto> AddItem(int cartId, CartItemDto dto)
        {
            var existingItem = await _context.CartItems
                .FirstOrDefaultAsync(ci => ci.CartId == cartId && ci.ProductId == dto.ProductId);

            if (existingItem != null)
            {
                existingItem.Quantity += dto.Quantity;
            }
            else
            {
                var item = new CartItem
                {
                    CartId = cartId,
                    ProductId = dto.ProductId,
                    Quantity = dto.Quantity,
                    UnitPrice = dto.UnitPrice
                };
                _context.CartItems.Add(item);
            }

            await _context.SaveChangesAsync();
            return dto;
        }

        public async Task<bool> RemoveItem(int cartId, int productId)
        {
            var item = await _context.CartItems.FirstOrDefaultAsync(ci => ci.CartId == cartId && ci.ProductId == productId);
            if (item == null) return false;

            _context.CartItems.Remove(item);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<CartItemDto> UpdateItem(int cartId, CartItemDto dto)
        {
            var item = await _context.CartItems.FirstOrDefaultAsync(ci => ci.CartId == cartId && ci.ProductId == dto.ProductId);
            if (item == null) return null;

            item.Quantity = dto.Quantity;
            item.UnitPrice = dto.UnitPrice;
            await _context.SaveChangesAsync();
            return dto;
        }
    }
}
