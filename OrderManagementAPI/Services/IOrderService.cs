using OrderManagementAPI.DTOs;
using OrderManagementAPI.Models;

namespace OrderManagementAPI.Services
{
    public interface IOrderService
    {
       List<Order> GetOrders();
       List<Order> GetOrderById(int userId);
       Order CreateOrder(CreateOrderDto dto);
       Order UpdateOrderById(UpdateOrderDto dto);
       Order CancelOrderById(CancelOrderDto dto);
    }
}
