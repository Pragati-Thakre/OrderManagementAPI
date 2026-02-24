using Microsoft.AspNetCore.Mvc;
using OrderManagementAPI.DTOs;
using OrderManagementAPI.Models;
using OrderManagementAPI.Services;

namespace OrderManagementAPI.Controllers
{
    [ApiController]
    [Route("[Controller]")]
    public class OrderController : ControllerBase
    {
        private readonly IOrderService _orderService;
        public OrderController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        [HttpGet]
        public IActionResult GetOrders()
        {
            return Ok(_orderService.GetOrders());
        }
        [HttpGet("{id}")]
        public IActionResult GetOrderById(int Userid)
        {
            var order = _orderService.GetOrderById(Userid);
            if (order == null) return NotFound();
            return Ok(order);
        }
        [HttpPut("{id}")]
        public IActionResult UpdateOrderById(UpdateOrderDto dto)
        {
            var order = _orderService.UpdateOrderById(dto);
            if(order == null) return NotFound();
            return Ok(order);
        }
        [HttpPost("{id}")]
        public IActionResult CreateOrderById(CreateOrderDto dto)
        {
           var order = _orderService.CreateOrder(dto);
            return CreatedAtAction(nameof(GetOrderById), new { id = order.Id }, order);
        }

        [HttpDelete("{id}")]
        public IActionResult CancelOrderById(CancelOrderDto dto)
        {
            var order = _orderService.CancelOrderById(dto);
            if (order == null) return NotFound();
            return Ok(order);
        }
    }
}
