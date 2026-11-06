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

        return await context.Customers
           .Select(e => e.CustomerNumber == customerNumber)
           .AnyAsync();
    }

    public async Task<List<Customer>> GetAllAsync()
    {
        return await context.Customers.ToListAsync();
    }
}
