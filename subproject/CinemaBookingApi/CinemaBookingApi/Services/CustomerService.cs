using CinemaBookingApi.DTOs.Customer;
using CinemaBookingApi.Models;
using CinemaBookingApi.Repositories.Interfaces;
using CinemaBookingApi.Services.Interfaces;

namespace CinemaBookingApi.Services
{
    public class CustomerService : ICustomerService
    {
        private readonly ICustomerRepository _customerRepository;

        public CustomerService(ICustomerRepository customerRepository)
        {
            _customerRepository = customerRepository;
        }

        public async Task<CustomerDto> CreateAsync(CreateCustomerRequest request)
        {
            var customer = new Customer
            {
                Name = request.Name,
                Email = request.Email
            };

            var created = await _customerRepository.AddAsync(customer);

            return new CustomerDto
            {
                Id = created.Id,
                Name = created.Name,
                Email = created.Email
            };
        }

        public async Task<CustomerDto?> GetByIdAsync(int id)
        {
            var customer = await _customerRepository.GetByIdAsync(id);
            if (customer == null) return null;

            return new CustomerDto
            {
                Id = customer.Id,
                Name = customer.Name,
                Email = customer.Email
            };
        }

        public async Task<List<CustomerDto>> GetAllAsync()
        {
            var customers = await _customerRepository.GetAllAsync();

            return customers.Select(c => new CustomerDto
            {
                Id = c.Id,
                Name = c.Name,
                Email = c.Email
            }).ToList();
        }

        public async Task<CustomerDto?> UpdateAsync(int id, UpdateCustomerRequest request)
        {
            var existing = await _customerRepository.GetByIdAsync(id);
            if (existing == null) return null;

            existing.Name = request.Name;
            existing.Email = request.Email;

            var updated = await _customerRepository.UpdateAsync(existing);

            return new CustomerDto
            {
                Id = updated.Id,
                Name = updated.Name,
                Email = updated.Email
            };
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _customerRepository.DeleteAsync(id);
        }
    }
}