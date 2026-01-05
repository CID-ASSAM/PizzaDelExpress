using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PizzaDelExpress.Actor.Interfaces;
using PizzaDelExpress.Data;
using PizzaDelExpress.Models;

namespace PizzaDelExpress.Actor.Services
{
    public class PizzaService : IPizzaService
    {
        private readonly MyDbContext _context;

        public PizzaService(MyDbContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<Pizza>> GetPizzaList()
        {
            return await _context.Pizzas.Where(x=>x.IsActive==true).ToListAsync();
        }

        public async Task<string> AddPizza(Pizza pizza)
        {
            if (pizza == null)
            {
                return $"Pizza Information is invalid.";
            }

            _context.Pizzas.Add(pizza);
            var checkSave = await _context.SaveChangesAsync();

            if (checkSave != null)
            {
                return $"{pizza.PName} pizza information has been saved.";
            }
            else
            {
                return "No status found.";
            }
        }

        public async Task<string> UpdatePizza(int Id, Pizza pizza)
        {
            if (pizza.PName == "string" && pizza.Price== 0 && pizza.Description =="string")
            {
                return "Pizza Information is invalid.";
            }

            var existsPizza = await _context.Pizzas.FirstOrDefaultAsync(c => c.Id == Id);

            if (existsPizza == null)
            {
                return $"No such pizza exists.";
            }
            else
            {
                if (existsPizza.PName != pizza.PName && pizza.PName != "string")
                {
                    existsPizza.PName = pizza.PName;
                }

                if (existsPizza.Description!= pizza.Description && pizza.Description != "string")
                {
                    existsPizza.Description = pizza.Description;
                }

                if (existsPizza.Price != pizza.Price && pizza.Price != 0)
                {
                    existsPizza.Price = pizza.Price;
                }

                existsPizza.ModifiedDate = DateTime.Now;
                existsPizza.ModifiedBy = "PizzaBoy";
            }
            var checkSave = await _context.SaveChangesAsync();

            if (checkSave != null)
            {
                return $"{existsPizza.PName} pizza information has been updated.";
            }
            else
            {
                return "No status found.";
            }
        }




    }
}
