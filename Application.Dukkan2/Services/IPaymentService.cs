
using Application.Dukkan2.Dtos;

namespace Application.Dukkan2.Services
{
    public interface IPaymentService
    {
        Task<IReadOnlyList<PaymentDto>> GetAllAsync();
        Task<PaymentDto?> GetByIdAsync(int id);
        Task<PaymentDto> CreateAsync(CreatePaymentDto dto);
        Task<bool> UpdateAsync(int id, UpdatePaymentDto dto);
        Task<bool> DeleteAsync(int id);
    }
}
