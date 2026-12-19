
using Application.Dukkan2.Dtos;
using Domain.Dukkan2.Models.PaymentModule;
using Application.Dukkan2.Interfaces;
using Application.Dukkan2.Mappings;

namespace Application.Dukkan2.Services
{
    public class PaymentService : IPaymentService
    {
        public readonly IPaymentRepository _payment;

        public PaymentService(IPaymentRepository payment)
        {
            _payment = payment;
        }

        public async Task<IReadOnlyList<PaymentDto>> GetAllAsync()
        {
            var list = await _payment.GetAllAsync();
            return list.Select(i => i.ToDto()).ToList();
        }

        public async Task<PaymentDto?> GetByIdAsync(int id)
        {
            var payment = await _payment.GetByIdAsync(id);
            return payment?.ToDto();
        }

        public async Task<PaymentDto> CreateAsync(CreatePaymentDto dto)
        {
            var paymentEntity = new Payment
            {
                amount = dto.amount,
                Method = dto.Method,
                PaidAt = dto.PaidAt,
                OrderId = dto.OrderId
            };

            await _payment.AddAsync(paymentEntity);
            await _payment.SaveChangesAsync();

            return paymentEntity.ToDto();
        }

        public async Task<bool> UpdateAsync(int id, UpdatePaymentDto dto)
        {
            var payment = await _payment.GetByIdAsync(id);

            if (payment is null)
                return false;

            payment.amount = dto.amount;
            payment.Method = dto.Method;
            payment.PaidAt = dto.PaidAt;
            payment.OrderId = dto.OrderId;

            _payment.Update(payment);
            await _payment.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var payment = await _payment.GetByIdAsync(id);

            if (payment == null)
                return false;

            _payment.Delete(payment);
            await _payment.SaveChangesAsync();

            return true;
        }
    }
}
