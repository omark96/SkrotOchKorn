using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Interfaces;

public interface ICustomerRepository
{
    Task<bool> CustomerNumberExists(string customerNumber);
    void AddCustomer(Customer customer);
    Task<bool> SaveChangesAsync();
    Task<List<Customer>> GetAllAsync();
}
