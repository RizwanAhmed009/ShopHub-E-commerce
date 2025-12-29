using System.Text.Json.Serialization;

namespace ShopHub.Models
{
    public class Cart
    {
        public int CartId { get; set; }
        public int UserId { get; set; }
        public User User { get; set; }

        [JsonIgnore]
        public ICollection<CartItem> CartItems { get; set; }
    }
}
