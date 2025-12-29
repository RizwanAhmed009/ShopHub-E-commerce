using ShopHub.Models;
using ShopHub.Repositories.Interfaces;
using ShopHub.Services.Interfaces;

namespace ShopHub.Services
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _orderRepo;
        private readonly ICartRepository _cartRepo;

        public OrderService(IOrderRepository orderRepo, ICartRepository cartRepo)
        {
            _orderRepo = orderRepo;
            _cartRepo = cartRepo;
        }

        public Task<IEnumerable<Order>> GetAllOrders()
            => _orderRepo.GetAllOrders();

        public Task<IEnumerable<Order>> GetOrdersByUserId(int userId)
            => _orderRepo.GetOrdersByUserId(userId);

        public Task<Order?> GetOrderById(int orderId)
            => _orderRepo.GetOrderById(orderId);

        public async Task<Order> Checkout(int userId)
        {
            var cart = await _cartRepo.GetCartByUserId(userId);
            if (cart == null || !cart.CartItems.Any())
                throw new Exception("Cart is empty");

            var order = new Order
            {
                UserId = userId,
                Status = OrderStatus.Pending,
                OrderItems = cart.CartItems.Select(ci => new OrderItem
                {
                    ProductId = ci.ProductId,
                    Quantity = ci.Quantity,
                    UnitPrice = ci.UnitPrice
                }).ToList(),
                TotalAmount = cart.CartItems.Sum(ci => ci.UnitPrice * ci.Quantity)
            };

            await _cartRepo.ClearCart(userId);
            return await _orderRepo.AddOrder(order);
        }

        public async Task<Order> ConfirmOrder(int orderId, int userId, bool isAdmin)
        {
            var order = await ValidateOrder(orderId, userId, isAdmin);
            if (order.Status != OrderStatus.Pending)
                throw new Exception("Only pending orders can be confirmed");

            order.Status = OrderStatus.Confirmed;
            return await _orderRepo.UpdateOrder(order);
        }

        public async Task<Order> ShipOrder(int orderId, int userId, bool isAdmin)
        {
            var order = await ValidateOrder(orderId, userId, isAdmin);
            if (order.Status != OrderStatus.Confirmed)
                throw new Exception("Only confirmed orders can be shipped");

            order.Status = OrderStatus.Shipped;
            return await _orderRepo.UpdateOrder(order);
        }

        public async Task<Order> DeliverOrder(int orderId, int userId, bool isAdmin)
        {
            var order = await ValidateOrder(orderId, userId, isAdmin);
            if (order.Status != OrderStatus.Shipped)
                throw new Exception("Only shipped orders can be delivered");

            order.Status = OrderStatus.Delivered;
            return await _orderRepo.UpdateOrder(order);
        }

        public async Task<Order> CancelOrder(int orderId, int userId, bool isAdmin)
        {
            var order = await ValidateOrder(orderId, userId, isAdmin);

            if (order.Status == OrderStatus.Shipped || order.Status == OrderStatus.Delivered)
                throw new Exception("Order cannot be cancelled");

            order.Status = OrderStatus.Cancelled;
            return await _orderRepo.UpdateOrder(order);
        }

        private async Task<Order> ValidateOrder(int orderId, int userId, bool isAdmin)
        {
            var order = await _orderRepo.GetOrderById(orderId)
                        ?? throw new Exception("Order not found");

            if (order.UserId != userId && !isAdmin)
                throw new Exception("Not allowed");

            return order;
        }
    }
}
