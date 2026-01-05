using Microsoft.EntityFrameworkCore;
using PizzaDelExpress.Actor.Interfaces;
using PizzaDelExpress.Data;
using PizzaDelExpress.Models;

namespace PizzaDelExpress.Actor.Services
{
    public class StatusService : IStatusService
    {
        private readonly MyDbContext _context;

        public StatusService(MyDbContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<OrderStatus>> GetStatusList()
        {
            return await _context.Statuses.Where(x => x.IsActive == true).ToListAsync();
        }

        public async Task<string> AddStatus(OrderStatus status)
        {
            if (status == null)
            {
                return $"Customer Information is invalid.";
            }

            _context.Statuses.Add(status);
            var checkSave = await _context.SaveChangesAsync();

            if (checkSave != null)
            {
                return $"{status.Status} status information has been saved.";
            }
            else
            {
                return "No status found.";
            }
        }
    }
}
