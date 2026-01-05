using PizzaDelExpress.Models;

namespace PizzaDelExpress.Actor.Interfaces
{
    public interface ICustomerService
    {
        Task<IEnumerable<Customer>> GetCustomerList();
        Task<string> AddCustomer(Customer customer);

    }
}
