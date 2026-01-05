using Microsoft.EntityFrameworkCore;
using PizzaDelExpress.Actor.Interfaces;
using PizzaDelExpress.Data;
using PizzaDelExpress.Models;
using PizzaDelExpress.ViewModels;

namespace PizzaDelExpress.Actor.Services
{
    public class OrderService : IOrderService
    {
        private readonly MyDbContext _context;

        public OrderService(MyDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<OrderList>> GetOrderList()
        {
            var oList= await _context.Transactions.Where(x => x.IsActive == true && x.StatusID!=4).ToListAsync();                        
            var infoList = new List<OrderList>();
            if (oList != null)
            { 
                foreach (var o in oList) 
                {
                    var customer = await _context.Customers.FirstOrDefaultAsync(x => x.Id == o.CustomerID);
                    var pInfo = await _context.Pizzas.FirstOrDefaultAsync(x => x.Id == o.PizzaID);
                    var status = await _context.Statuses.FirstOrDefaultAsync(x => x.Id == o.StatusID);

                    infoList.Add(new OrderList {
                        OrderId = o.OrderID,
                        CustomerName= customer.Name,
                        CustomerAddress =customer.Address,
                        CustomerPhone = customer.Phone,
                        Pizza = pInfo.PName,
                        Quantity = o.Quantity,
                        Status = status.Status,
                        CreatedOn= o.CreatedDate
                    });
                                       
                }
            }

            return infoList;
        }

        public async Task<string> AddOrder(int customerID,List<OrderViewModel> order)
        {
            if (order == null)
            {
                return $"Pizza Information is invalid.";
            }

            var customerExists = await _context.Customers.FirstOrDefaultAsync(x=>x.Id==customerID && x.IsActive==true);
            if (customerExists == null)
            {
                return "Customer doesn't exist.";
            }
            else
            {
                var orders = new List<OrderTransaction>(); 
                foreach(var input in order)
                {
                    var pizzaExists = await _context.Pizzas.FirstOrDefaultAsync(x=>x.Id==input.PizzaID && x.IsActive==true);
                    if (pizzaExists == null)
                    {
                        return "Pizza doesn't exist.";
                    }
                    else
                    {
                        var orderId = _context.Transactions.OrderByDescending(x => x.Id).FirstOrDefault();
                        if (orderId == null)
                        {
                            var Sorder = new OrderTransaction
                            {
                                PizzaID = input.PizzaID,
                                Quantity = input.Quantity,
                                Price = input.Quantity * pizzaExists.Price,
                                CustomerID = customerID,
                                OrderID =  1,
                                StatusID = 1,

                            };
                            orders.Add(Sorder);
                        }
                        else
                        { 
                            var Sorder = new OrderTransaction
                            {
                                PizzaID = input.PizzaID,
                                Quantity = input.Quantity,
                                Price = input.Quantity * pizzaExists.Price,
                                CustomerID = customerID,
                                OrderID = orderId.OrderID + 1,
                                StatusID = 1,

                            };
                        orders.Add(Sorder);
                        }
                    }
                    orders.ToList();
                  await _context.Transactions.AddRangeAsync(orders);
                }
            }

            var checkSave = await _context.SaveChangesAsync();

            if (checkSave != null)
            {
                return "Order information has been saved.";
            }
            else
            {
                return "Contact admin for support.";
            }
        }

        public async Task<string> UpdateOrder(int OrderID, string Status)
        {

            var order = await _context.Transactions.Where(x => x.OrderID == OrderID && x.IsActive == true).ToListAsync();
            foreach (var item in order) 
            {
                var status = await _context.Statuses.FirstOrDefaultAsync(x => x.Status == Status && x.IsActive == true && x.Id != 4);
                if (item.StatusID >= status.Id)
                {
                    return "Order Status can't be rolled back.";
                }

                else
                {
                  item.StatusID = status.Id;
                  item.ModifiedDate = DateTime.Now;
                    item.ModifiedBy = "PizzaBoy";  
                }
            }
             var checkSave = await _context.SaveChangesAsync();

            if (checkSave != null)
            {
                return "Order status has been updated.";
            }
            else
            {
                return "Contact admin for support.";
            }
        }

        public async Task<string> CancelOrder(int OrderID)
        {

            var order = await _context.Transactions.Where(x => x.OrderID == OrderID && x.IsActive == true && x.StatusID!=4).ToListAsync();
            foreach (var item in order)
            {
                item.StatusID = 4;
                item.IsActive = false;
                item.ModifiedDate = DateTime.Now;
                item.ModifiedBy = "PizzaBoy";
            }
            var checkSave = await _context.SaveChangesAsync();

            if (checkSave != null && checkSave!=0)
            {
                return "Order has been Cancelled.";
            }
            else
            {
                return "Contact admin for support.";
            }
        }
    }
}
