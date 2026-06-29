namespace TwinandTwinkle.Models
{
    public class Order
    {
        public int Id { get; set; }
        public string UserId { get; set; }  // Authenticated user
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string ShippingAddress { get; set; }
        public string City { get; set; }
        public string PostalCode { get; set; }
        public string PaymentMethod { get; set; } = "COD";
        public decimal SubTotal { get; set; }
        public decimal Tax { get; set; }
        public decimal Total { get; set; }
        public string Status { get; set; } = "Pending"; // Pending, Paid, Shipped
        public DateTime OrderDate { get; set; } = DateTime.Now;
        public virtual ICollection<OrderItem> OrderItems { get; set; }
    }
}
