namespace OrderManagementAPI.Models
{
    public class Order
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public decimal Amount { get; set; }
        public string Status { get; set; }// Pending, Completed, Cancelled
        public DateTime CreatedAt { get; set; }

    }
}
