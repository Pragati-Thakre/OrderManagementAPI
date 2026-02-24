namespace OrderManagementAPI.DTOs
{
    public class CreateOrderDto
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public decimal Amount { get; set; }
    }
}
