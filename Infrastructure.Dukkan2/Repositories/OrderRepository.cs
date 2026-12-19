
using Domain.Dukkan2.Models.OrderModule;
using Application.Dukkan2.Interfaces;
using Infrastructure.Dukkan2.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Dukkan2.Repositories
{
    public class OrderRepository : IOrderRepository
    {
        private readonly ApplicationDbContext _db;

        public OrderRepository(ApplicationDbContext context)
        {
            _db = context;
        }

        public async Task<IReadOnlyList<orders>> GetAllAsync()
        {
            return await _db.Orders
                .Include(o => o.Customer)
                .ToListAsync();
        }

        public async Task<orders> GetByIdAsync(int id)
        {
            return await _db.Orders
                .Include(o => o.Customer)
                .FirstOrDefaultAsync(o => o.Id == id);
        }

        public async Task<orders> AddAsync(orders order)
        {
            await _db.Orders.AddAsync(order);
            return order;
        }

        public void Update(orders order)
        {
            _db.Orders.Update(order);
        }

        public void Delete(orders order)
        {
            _db.Orders.Remove(order);
        }

        public async Task<int> SaveChangesAsync()
        {
            return await _db.SaveChangesAsync();
        }
    }
}
