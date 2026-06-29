namespace TwinandTwinkle.Models.DTO
{
    public class OrderDto
    {
        // User information
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }

        // Shipping
        public string ShippingAddress { get; set; }
        public string City { get; set; }
        public string PostalCode { get; set; }

        // Payment
        public string PaymentMethod { get; set; } = "COD";

        // Cart items
        public List<CartItemDto> Items { get; set; } = new List<CartItemDto>();
    }

    public class CartItemDto
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public string CustomizationNote { get; set; }
    }
}
