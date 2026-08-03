using CinemaBookingApi.DTOs.Customer;

namespace CinemaBookingApi.Services.Interfaces
{
    public interface ICustomerService
    {
        Task<CustomerDto> CreateAsync(CreateCustomerRequest request);
        Task<CustomerDto?> GetByIdAsync(int id);
        Task<List<CustomerDto>> GetAllAsync();
        Task<CustomerDto?> UpdateAsync(int id, UpdateCustomerRequest request);
        Task<bool> DeleteAsync(int id);
    }
}