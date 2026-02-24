using Microsoft.AspNetCore.Http.HttpResults;
using OrderManagementAPI.DTOs;
using OrderManagementAPI.Models;

namespace OrderManagementAPI.Services
{
    public class OrderService : IOrderService
    {
        private readonly List<Order> _orderList = new List<Order>();

        public Order CreateOrder(CreateOrderDto dto)
        {

            if (dto.Amount == 0)
                throw new Exception("Can not process this order");

            var order = new Order
            {
                Id = dto.Id,
                Amount = dto.Amount,
                UserId = dto.UserId,
                Status = "Pending",
                CreatedAt = DateTime.UtcNow,
            };

            _orderList.Add(order);

            order.Status = "Completed";

            return order;

        }

        public List<Order> GetOrderById(int Userid)
        {
            return _orderList.Where(o => o.UserId == Userid).ToList();
        }
       
        public List<Order> GetOrders() => _orderList;

        public Order UpdateOrderById(UpdateOrderDto dto)
        {
            var order = _orderList.FirstOrDefault(o => o.Id == dto.Id);

            if (order == null)
                throw new Exception("Order not found");

            order.Status = "Completed";
            
            return order;
        }

        public Order CancelOrderById(CancelOrderDto dto)
        {
            var order = _orderList.FirstOrDefault(o => o.Id == dto.Id);

            if (order == null)
                throw new Exception("Order Not Found");

            if (order.Status == "Cancelled")
                throw new Exception("Order Already Cancelled");

            order.Status = "Cancelled";

            return order;
        }
    }
}
