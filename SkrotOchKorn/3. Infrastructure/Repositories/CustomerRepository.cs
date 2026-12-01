using Domain.Entities;
using Domain.Interfaces;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class CustomerRepository(ApplicationDbContext context) : ICustomerRepository
{
    public async Task<bool> CustomerNumberExists(string customerNumber)
    {

        return await context.Customers.AnyAsync(c => c.CustomerNumber == customerNumber);
    }

    public async Task<bool> AddCustomer(Customer customer)
    {
        context.Customers.Add(customer);
        return await SaveChangesAsync();
    }

    public async Task<bool> SaveChangesAsync()
    {
        try
        {
            return await context.SaveChangesAsync() > 0;
        }
        catch (DbUpdateException ex)
        {
            foreach (var entry in ex.Entries)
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

    public async Task<Customer?> GetCustomerByApplicationUserIdAsync(string userId)
    {
        return await context.Customers.FirstOrDefaultAsync(c => c.UserId == userId);
    }

    public async Task<Customer?> GetCustomerByIdAsync(int id)
        => await context.Customers.FirstOrDefaultAsync(c => c.Id == id);

    public async Task<bool> UpdateCustomerAsync(Customer customer)
    {
        context.Customers.Update(customer);
        return await SaveChangesAsync();
    }

    public async Task<bool> DeleteAsync(Customer customer)
    {
        var user = await context.Users.FirstOrDefaultAsync(u => u.Id == customer.UserId);

        if (user is not null)
            context.Users.Remove(user);
        else
            context.Customers.Remove(customer);

        return await SaveChangesAsync();
    }

    public async Task<Customer?> GetCustomerByIdWithBookingsAsync(int customerId)
    {
        return await context.Customers
            .Include(c => c.Bookings)
            .Where(c => c.Id == customerId)
            .FirstOrDefaultAsync();
    }
}
