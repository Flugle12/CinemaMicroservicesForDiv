using System;
using Customer.API.Data;
using Customer.API.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Customer.API.Services;

public class CustomerService : ICustomerService
{
    private readonly CustomerDbContext _context;
    private readonly ILogger<CustomerService> _logger;

   public CustomerService(CustomerDbContext context, ILogger<CustomerService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<IEnumerable<Models.Customer>> GetAllCustomersAsync()
    {
        _logger.LogInformation("Fetching all customers");
        return await _context.Customers.ToListAsync();
    }

    public async Task<Models.Customer> GetCustomerByIdAsync(int id)
    {
        _logger.LogInformation($"Fetching customer with id {id}");
        return await _context.Customers.FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task<Models.Customer> GetCustomerByEmailAsync(string email)
    {
        _logger.LogInformation($"Fetching customer with email {email}");
        return await _context.Customers.FirstOrDefaultAsync(c => c.Email == email);
    }

    public async Task<Models.Customer> CreateCustomerAsync(Models.Customer customer)
    {
        _logger.LogInformation($"Creating customer: {customer.Email}");

        if (await _context.Customers.AnyAsync(c => c.Email == customer.Email))
            throw new InvalidOperationException("Customer with this email already exists");

        customer.CreatedAt = DateTime.UtcNow;
        customer.UpdatedAt = DateTime.UtcNow;

        _context.Customers.Add(customer);
        await _context.SaveChangesAsync();

        _logger.LogInformation($"Customer created with id {customer.Id}");
        return customer;
    }

    public async Task<Models.Customer> UpdateCustomerAsync(int id, Models.Customer customer)
    {
        _logger.LogInformation($"Updating customer {id}");

        var existingCustomer = await _context.Customers.FirstOrDefaultAsync(c => c.Id == id);
        if (existingCustomer == null)
            throw new KeyNotFoundException($"Customer with id {id} not found");

        existingCustomer.FirstName = customer.FirstName;
        existingCustomer.LastName = customer.LastName;
        existingCustomer.Email = customer.Email;
        existingCustomer.PhoneNumber = customer.PhoneNumber;
        existingCustomer.PromoCode = customer.PromoCode;
        existingCustomer.UpdatedAt = DateTime.UtcNow;

        _context.Customers.Update(existingCustomer);
        await _context.SaveChangesAsync();

        return existingCustomer;
    }

    public async Task<bool> DeleteCustomerAsync(int id)
    {
        _logger.LogInformation($"Deleting customer {id}");

        var customer = await _context.Customers.FirstOrDefaultAsync(c => c.Id == id);
        if (customer == null)
            return false;

        _context.Customers.Remove(customer);
        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<bool> CustomerExistsAsync(int id)
    {
        return await _context.Customers.AnyAsync(c => c.Id == id);
    }
}
