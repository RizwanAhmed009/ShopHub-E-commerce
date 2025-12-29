using ShopHub.DTOs;

namespace ShopHub.Services.Interfaces
{
    public interface ICartService
    {
        Task<IEnumerable<CartItemDto>> GetItemsByUserId(int userId);
        Task<CartItemDto> AddItem(int userId, CartItemDto dto);
        Task<CartItemDto> UpdateItem(int userId, CartItemDto dto);
        Task<bool> RemoveItem(int userId, int productId);
        Task<bool> ClearCart(int userId);
    }
}
