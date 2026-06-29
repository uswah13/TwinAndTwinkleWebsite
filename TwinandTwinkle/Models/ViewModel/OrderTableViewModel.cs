namespace TwinandTwinkle.Models.ViewModel
{
    public class OrderTableViewModel
    {
        public List<OrderDetail> Orders { get; set; }
    }

    public class OrderDetail
    {
        public int Id { get; set; }
        public string CustomerEmail { get; set; }
        public decimal Total { get; set; }
        public string Status { get; set; }
        public DateTime OrderDate { get; set; }
        public List<OrderItemViewModel> Items { get; set; }
    }

    public class OrderItemViewModel
    {
        public string ProductName { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }
        public string? CustomizationNote { get; set; }
    }

}
