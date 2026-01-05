using Microsoft.EntityFrameworkCore;
using PizzaDelExpress.Actor.Interfaces;
using PizzaDelExpress.Data;
using PizzaDelExpress.Models;


namespace PizzaDelExpress.Actor.Services
{
    public class CustomerService : ICustomerService
    {
        private readonly MyDbContext _context;

        public CustomerService(MyDbContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<Customer>> GetCustomerList()
        {
            return await _context.Customers.Where(x => x.IsActive == true).ToListAsync();
        }

        public async Task<string> AddCustomer(Customer customer)
        {
            if (customer == null)
            {
                return $"Customer Information is invalid.";
            }

            _context.Customers.Add(customer);
            var checkSave = await _context.SaveChangesAsync();

            if (checkSave != null)
            {
                return $"{customer.Name} customer information has been saved.";
            }
            else
            {
                return "No status found.";
            }
        }
    }
}
