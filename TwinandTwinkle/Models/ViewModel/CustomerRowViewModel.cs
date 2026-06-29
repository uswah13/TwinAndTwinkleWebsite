namespace TwinandTwinkle.Models.ViewModel
{
    public class CustomerRowViewModel
    {
        public string UserId { get; set; }
        public string Email { get; set; }
        public int TotalOrders { get; set; }
        public string LatestOrderStatus { get; set; } = "No Orders";
        
    }
}
