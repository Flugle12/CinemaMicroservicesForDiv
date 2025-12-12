using System;

namespace Customer.API.Services.Interfaces;

 public interface ICustomerService
{
    Task<IEnumerable<Models.Customer>> GetAllCustomersAsync();
    Task<Models.Customer> GetCustomerByIdAsync(int id);
    Task<Models.Customer> GetCustomerByEmailAsync(string email);
    Task<Models.Customer> CreateCustomerAsync(Models.Customer customer);
    Task<Models.Customer> UpdateCustomerAsync(int id, Models.Customer customer);
    Task<bool> DeleteCustomerAsync(int id);
    Task<bool> CustomerExistsAsync(int id);
}