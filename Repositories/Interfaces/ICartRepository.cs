using ShopHub.DTOs;
using ShopHub.Models;

namespace ShopHub.Repositories.Interfaces
{
    public interface ICartRepository
    {
        Task<CartItemDto> AddItem(int cartId, CartItemDto dto);
        Task<CartItemDto> UpdateItem(int cartId, CartItemDto dto);
        Task<bool> RemoveItem(int cartId, int productId);
        Task<Cart?> GetCartByUserId(int userId);
        Task<Cart> CreateCart(int userId);
        Task<bool> ClearCart(int userId);
        Task<IEnumerable<CartItemDto>> GetItemsByUserId(int userId);
    }
}
