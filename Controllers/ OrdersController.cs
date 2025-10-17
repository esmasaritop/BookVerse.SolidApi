using BookVerse.SolidApi.Models;
using BookVerse.SolidApi.Services;
using Microsoft.AspNetCore.Mvc;
using System;

namespace BookVerse.SolidApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrdersController : ControllerBase
    {
        private readonly OrderService _orderService;

        public OrdersController(OrderService orderService)
        {
            _orderService = orderService;
        }

        [HttpPost]
        public IActionResult CreateOrder([FromBody] Order order)
        {
            try
            {
                if (order == null) return BadRequest("Order body is required.");
                if (string.IsNullOrWhiteSpace(order.PaymentMethod)) return BadRequest("PaymentMethod is required.");
                _orderService.ProcessOrder(order);
                return Ok(new { message = "Sipariş başarıyla işlendi.", orderId = order.OrderId });
            }
            catch (NotImplementedException nie)
            {
                return BadRequest(new { error = nie.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = "Sunucu hatası.", details = ex.Message });
            }
        }
    }
}
