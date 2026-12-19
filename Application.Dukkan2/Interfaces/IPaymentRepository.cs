
using Domain.Dukkan2.Models.PaymentModule;

namespace Application.Dukkan2.Interfaces
{
    public interface IPaymentRepository
    {
        Task<IReadOnlyList<Payment>> GetAllAsync();
        Task<Payment> GetByIdAsync(int id);
        Task<Payment> AddAsync(Payment payment);
        void Update(Payment payment);
        void Delete(Payment payment);
        Task<int> SaveChangesAsync();
    }
}
