using Domain.Entities;
using Domain.Interfaces;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Repositories;

public class CustomerRepository(ApplicationDbContext context) : ICustomerRepository
{
    public async Task<bool> CustomerNumberExists(string customerNumber)
    {

        return await context.Customers.AnyAsync(c => c.CustomerNumber == customerNumber);
    }

    public void AddCustomer(Customer customer)
    {
        context.Customers.Add(customer);
    }

    public async Task<bool> SaveChangesAsync()
    {
        try
        {
            return await context.SaveChangesAsync() > 0;
        }
        catch(DbUpdateException ex)
        {
            foreach(var entry in ex.Entries)
            {
                entry.State = EntityState.Detached;
            }
            return false;
        }
    }

    public async Task<List<Customer>> GetAllAsync()
    {
        return await context.Customers.ToListAsync();
    }
}
