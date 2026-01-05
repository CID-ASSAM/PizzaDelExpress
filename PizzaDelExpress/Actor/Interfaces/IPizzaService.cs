using Microsoft.AspNetCore.Mvc;
using PizzaDelExpress.Models;

namespace PizzaDelExpress.Actor.Interfaces
{
    public interface IPizzaService
    {
        Task<IEnumerable<Pizza>> GetPizzaList();
        Task <string> AddPizza (Pizza pizza);
        Task<string> UpdatePizza(int Id,Pizza pizza);
    }
}
