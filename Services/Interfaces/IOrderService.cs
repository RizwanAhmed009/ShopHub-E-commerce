using ShopHub.Models;

namespace ShopHub.Services.Interfaces
{
    public interface IOrderService
    {

        Task<IEnumerable<Order>> GetAllOrders();
        Task<IEnumerable<Order>> GetOrdersByUserId(int userId);
        Task<Order?> GetOrderById(int orderId);

        Task<Order> Checkout(int userId);

        Task<Order> ConfirmOrder(int orderId, int userId, bool isAdmin);
        Task<Order> ShipOrder(int orderId, int userId, bool isAdmin);
        Task<Order> DeliverOrder(int orderId, int userId, bool isAdmin);
        Task<Order> CancelOrder(int orderId, int userId, bool isAdmin);
    }
}
