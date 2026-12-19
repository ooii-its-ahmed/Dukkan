
using Domain.Dukkan2.Models.PaymentModule;
using Application.Dukkan2.Interfaces;
using Infrastructure.Dukkan2.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Dukkan2.Repositories
{
    public class PaymentRepository : IPaymentRepository
    {
        private readonly ApplicationDbContext _db;

        public PaymentRepository(ApplicationDbContext context)
        {
            _db = context;
        }

        public async Task<IReadOnlyList<Payment>> GetAllAsync()
        {
            return await _db.Payments.ToListAsync();
        }

        public async Task<Payment> GetByIdAsync(int id)
        {
            return await _db.Payments.FindAsync(id);
        }

        public async Task<Payment> AddAsync(Payment payment)
        {
            await _db.Payments.AddAsync(payment);
            return payment;
        }

        public void Update(Payment payment)
        {
            _db.Payments.Update(payment);
        }

        public void Delete(Payment payment)
        {
            _db.Payments.Remove(payment);
        }

        public async Task<int> SaveChangesAsync()
        {
            return await _db.SaveChangesAsync();
        }
    }
}
