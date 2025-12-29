using System.Text.Json.Serialization;

namespace ShopHub.Models
{
    public class OrderItem
    {
        public int OrderItemId { get; set; }
        public int OrderId { get; set; }

        [JsonIgnore]
        public Order Order { get; set; }

        public int ProductId { get; set; }
        public decimal UnitPrice { get; set; }

        [JsonIgnore]
        public Product Product { get; set; }
        public int Quantity { get; set; }
        public decimal TotalPrice => UnitPrice * Quantity;
    }
}
