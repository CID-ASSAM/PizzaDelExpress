using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PizzaDelExpress.Actor.Interfaces;
using PizzaDelExpress.Models;

namespace PizzaDelExpress.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PizzaController : ControllerBase
    {
        private readonly IPizzaService _pizzaService;

        public PizzaController(IPizzaService pizzaService)
        {
            _pizzaService = pizzaService;
        }

        [HttpGet("GetAllPizzaList")]
        public async Task<ActionResult<IEnumerable<Pizza>>> GetAllPizzaList()
        {
            var pizzaList = await _pizzaService.GetPizzaList();
            return Ok(pizzaList);
        }

        [HttpPost("AddNewPizza")]
        public async Task<ActionResult<Pizza>> AddNewPizza(Pizza pizza)
        {
            string message = await _pizzaService.AddPizza(pizza);
            if (string.IsNullOrEmpty(message))
            {
                return NotFound("Message not available.");
            }
            return Ok(message);
        }

        [HttpPut("UpdatePizza")]
        public async Task<ActionResult<Pizza>> UpdatePizza(int id, Pizza pizza)
        {
            string message = await _pizzaService.UpdatePizza(id,pizza);
            if (string.IsNullOrEmpty(message))
            {
                return NotFound("Message not available.");
            }
            return Ok(message);
        }
    }
}
