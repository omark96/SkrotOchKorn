using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Interfaces;

public interface ICustomerRepository
{
    Task<bool> CustomerNumberExists(string customerNumber);
    Task<bool> AddCustomer(Customer customer);
    Task<bool> SaveChangesAsync();
    Task<List<Customer>> GetAllAsync();
    Task<Customer?> GetCustomerByApplicationUserIdAsync(string userId);
    Task<Customer?> GetCustomerByIdAsync(int id);
    Task<bool> UpdateCustomerAsync(Customer customer);
    Task<bool> DeleteAsync(Customer customer);
    Task<Customer?> GetCustomerByIdWithBookingsAsync(int customerId);
}
