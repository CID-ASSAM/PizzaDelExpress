using PizzaDelExpress.Models;
using PizzaDelExpress.ViewModels;

namespace PizzaDelExpress.Actor.Interfaces
{
    public interface IOrderService
    {
        Task<IEnumerable<OrderList>> GetOrderList();
        Task<string> AddOrder(int customerID, List<OrderViewModel> order);
        Task<string> UpdateOrder(int Id, string Status);
        Task<string> CancelOrder(int Id);
    }
}
