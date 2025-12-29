using ShopHub.Models;

namespace ShopHub.Repositories.Interfaces
{
    public interface IOrderRepository
    {
        Task<IEnumerable<Order>> GetAllOrders();
        Task<Order?> GetOrderById(int orderId);
        Task<Order> AddOrder(Order order);
        Task<Order> UpdateOrder(Order order);
        Task<bool> DeleteOrder(int orderId);
        Task<IEnumerable<Order>> GetOrdersByUserId(int userId);
    }
}
