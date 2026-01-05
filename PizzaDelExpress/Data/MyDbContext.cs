using Microsoft.EntityFrameworkCore;
using PizzaDelExpress.Models;
using System;

namespace PizzaDelExpress.Data
{
    public class MyDbContext : DbContext
    {
        public MyDbContext(DbContextOptions<MyDbContext> options) : base(options) { }

        public DbSet<Customer> Customers { get; set; }
        public DbSet<OrderStatus> Statuses { get; set; }
        public DbSet<OrderTransaction> Transactions { get; set; }
        public DbSet<Pizza> Pizzas { get; set; }

    }
}
