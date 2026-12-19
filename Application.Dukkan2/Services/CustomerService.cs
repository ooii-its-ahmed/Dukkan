
using Application.Dukkan2.Dtos;
using Domain.Dukkan2.Models.Users;
using Application.Dukkan2.Interfaces;
using Application.Dukkan2.Mappings;

namespace Application.Dukkan2.Services
{
    public class CustomerService : ICustomerService
    {
        public readonly ICustomerRepository _customer;

        public CustomerService(ICustomerRepository customer)
        {
            _customer = customer;
        }

        public async Task<IReadOnlyList<CustomerDto>> GetAllAsync()
        {
            var list = await _customer.GetAllAsync();
            return list.Select(i => i.ToDto()).ToList();
        }

        public async Task<CustomerDto?> GetByIdAsync(int id)
        {
            var customer = await _customer.GetByIdAsync(id);
            return customer?.ToDto();
        }

        public async Task<CustomerDto> CreateAsync(CreateCustomerDto dto)
        {
            var customerEntity = new Customer
            {
                FullName = dto.FullName,
                Email = dto.Email,
                Phone = dto.Phone,
                Address = dto.Address
            };

            await _customer.AddAsync(customerEntity);
            await _customer.SaveChangesAsync();

            return customerEntity.ToDto();
        }

        public async Task<bool> UpdateAsync(int id, UpdateCustomerDto dto)
        {
            var customer = await _customer.GetByIdAsync(id);

            if (customer is null)
                return false;

            customer.FullName = dto.FullName;
            customer.Email = dto.Email;
            customer.Phone = dto.Phone;
            customer.Address = dto.Address;

            _customer.Update(customer);
            await _customer.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var customer = await _customer.GetByIdAsync(id);

            if (customer == null)
                return false;

            _customer.Delete(customer);
            await _customer.SaveChangesAsync();

            return true;
        }
    }
}
