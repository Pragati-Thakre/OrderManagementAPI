namespace OrderManagementAPI.DTOs
{
    public class UpdateOrderDto
    {
        public int Id { get; set; }

        public string Status { get; set; }// Pending, Completed, Cancelled
    }
}
