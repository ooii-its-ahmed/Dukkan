
using Domain.Dukkan2.Models.OrderModule;
using Application.Dukkan2.Interfaces;
using Infrastructure.Dukkan2.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Dukkan2.Repositories
{
    public class OrderItemsRepository : IOrderItemsRepository
    {
        private readonly ApplicationDbContext _db;

        public OrderItemsRepository(ApplicationDbContext context)
        {
            _db = context;
        }

        public async Task<IReadOnlyList<OrderItems>> GetAllAsync()
        {
            return await _db.OrderItems
                .Include(o => o.Product)
                .ToListAsync();
        }

        public async Task<OrderItems> GetByIdAsync(int id)
        {
            return await _db.OrderItems
                .Include(o => o.Product)
                .FirstOrDefaultAsync(o => o.Id == id);
        }

        public async Task<OrderItems> AddAsync(OrderItems orderItems)
        {
            await _db.OrderItems.AddAsync(orderItems);
            return orderItems;
        }

        public void Update(OrderItems orderItems)
        {
            _db.OrderItems.Update(orderItems);
        }

        public void Delete(OrderItems orderItems)
        {
            _db.OrderItems.Remove(orderItems);
        }

        public async Task<int> SaveChangesAsync()
        {
            return await _db.SaveChangesAsync();
        }
    }
}
