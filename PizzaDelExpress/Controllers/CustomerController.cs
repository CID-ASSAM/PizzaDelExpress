using Microsoft.AspNetCore.Mvc;
using PizzaDelExpress.Actor.Interfaces;
using PizzaDelExpress.Models;

namespace PizzaDelExpress.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomerController : ControllerBase
    {
        private readonly ICustomerService _customerService;

        public CustomerController(ICustomerService customerService)
        {
            _customerService = customerService;
        }

        [HttpGet("GetAllCustomerList")]
        public async Task<ActionResult<IEnumerable<Customer>>> GetAllCustomerList()
        {
            var customerList = await _customerService.GetCustomerList();
            return Ok(customerList);
        }

        [HttpPost("AddNewCustomer")]
        public async Task<ActionResult<Customer>> AddNewCustomer(Customer customer)
        {
            string message = await _customerService.AddCustomer(customer);
            if (string.IsNullOrEmpty(message))
            {
                return NotFound("Message not available.");
            }
            return Ok(message);
        }

    }
}
