namespace OrderManagementAPI.DTOs
{
    public class CancelOrderDto
    {
        public int Id { get; set; }

        public string Status { get; set; }// Pending, Completed, Cancelled
    }
}
