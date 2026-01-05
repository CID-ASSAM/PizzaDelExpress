using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PizzaDelExpress.Actor.Interfaces;
using PizzaDelExpress.Actor.Services;
using PizzaDelExpress.Models;
using PizzaDelExpress.ViewModels;

namespace PizzaDelExpress.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController : ControllerBase
    {
        private readonly IOrderService _orderService;

        public OrderController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        [HttpGet("GetAllOrderList")]
        public async Task<ActionResult<IEnumerable<OrderList>>> GetAllOrderList()
        {
            var orderList = await _orderService.GetOrderList();
            return Ok(orderList);
        }

        [HttpPut("AddNewOrder")]
        public async Task<ActionResult<IEnumerable<OrderTransaction>>> AddNewOrder(int customerID,List<OrderViewModel> order)
        {
            string message = await _orderService.AddOrder(customerID, order);
            if (string.IsNullOrEmpty(message))
            {
                return NotFound("Message not available.");
            }
            return Ok(message);
        }

        [HttpPost("UpdateOrderStatus")]
        public async Task<ActionResult<OrderTransaction>> UpdateOrder(int id, string Status)
        {
            string message = await _orderService.UpdateOrder(id, Status);
            if (string.IsNullOrEmpty(message))
            {
                return NotFound("Message not available.");
            }
            return Ok(message);
        }

        [HttpPost("CancelOrder")]
        public async Task<ActionResult<OrderTransaction>> CancelOrder(int id)
        {
            string message = await _orderService.CancelOrder(id);
            if (string.IsNullOrEmpty(message))
            {
                return NotFound("Message not available.");
            }
            return Ok(message);
        }
    }
}
