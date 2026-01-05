using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PizzaDelExpress.Actor.Interfaces;
using PizzaDelExpress.Actor.Services;
using PizzaDelExpress.Models;

namespace PizzaDelExpress.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StatusController : ControllerBase
    {

        private readonly IStatusService _statusService;

        public StatusController(IStatusService statusService)
        {
            _statusService = statusService;
        }

        [HttpGet("GetAllStatusList")]
        public async Task<ActionResult<IEnumerable<OrderStatus>>> GetAllOrderList()
        {
            var statusList = await _statusService.GetStatusList();
            return Ok(statusList);
        }

        [HttpPost("AddNewStatus")]
        public async Task<ActionResult<OrderStatus>> AddNewStatus(OrderStatus status)
        {
            string message = await _statusService.AddStatus(status);
            if (string.IsNullOrEmpty(message))
            {
                return NotFound("Message not available.");
            }
            return Ok(message);
        }
    }
}
