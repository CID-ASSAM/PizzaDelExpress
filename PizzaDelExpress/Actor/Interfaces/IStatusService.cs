using PizzaDelExpress.Models;

namespace PizzaDelExpress.Actor.Interfaces
{
    public interface IStatusService
    {
        Task<IEnumerable<OrderStatus>> GetStatusList();
        Task<string> AddStatus(OrderStatus Status);
    }
}
