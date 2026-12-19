
using Application.Dukkan2.Dtos;
using Domain.Dukkan2.Models.Users;

namespace Application.Dukkan2.Mappings
{
    public static class CustomerMappings
    {
        public static CustomerDto ToDto(this Customer c) => new CustomerDto(
            c.Id, c.FullName, c.Email, c.Phone, c.Address);
    }
}
