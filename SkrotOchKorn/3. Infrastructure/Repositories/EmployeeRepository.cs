using Domain.Entities;
using Domain.Interfaces;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System.Numerics;
using Microsoft.IdentityModel.Tokens;

namespace Infrastructure.Repositories;

public class EmployeeRepository(ApplicationDbContext context) : IEmployeeRepository
{
   
    public async Task<bool> EmployeeNumberExists(string employeeNumber)
    {
        return await context.Employees.AnyAsync(e => e.EmployeeNumber == employeeNumber);
    }

    public async Task<List<Employee>> GetAllWithBookingsAsync()
    {
        return await context.Employees
            .Include(e => e.Machine)
            .ThenInclude(m => m.Bookings)
            .Where(e => e.Machine != null)
            .OrderBy(e => e.Name)
            .ToListAsync();
    }

    public async Task<List<Employee>> GetAllWithTitleAsync(string title)
    {
        return await context.Employees
            .Include(e => e.Title)
            .Include(e => e.Machine)
            .Where(e => e.Title.Name == title)
            .ToListAsync();
    }

    public async Task<List<Employee>> GetAllEmployeesAsync()
    {
        return await context.Employees
            .Include(e => e.Title)
            .Include(e => e.EmploymentType)
            .OrderBy(e => e.Name)
            .ToListAsync();
    }

    public async Task<Employee?> GetEmployeeByIdAsync(int employeeId)
    {
        return await context.Employees
            .Include(e => e.EmploymentType)
            .Include(e => e.Title)
            .Include(e => e.PayrollDetail)
            .FirstOrDefaultAsync(e => e.Id == employeeId);

    }

    public async Task<Employee?> GetEmployeeByUserIdAsync (string userId)
    {
        return await context.Employees.FirstOrDefaultAsync(e => e.UserId == userId);
    }

    public async Task<bool> SsnExistsAsync(string ssn)
    {
        return await context.Employees.AnyAsync(e => e.SSN == ssn );
    }

    public async Task<bool> EmailExistsAsync(string email)
    {
        return await context.Employees.AnyAsync(e => e.Email == email);
    }

    public async Task<bool> AddEmployeeAsync(Employee employee)
    {
        context.Employees.Add(employee);
        return await SaveChangesAsync();
    }

    private async Task<bool> SaveChangesAsync()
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

    public async Task<bool> UpdateEmployeeAsync(Employee employee)
    {
        return await SaveChangesAsync();
    }

    public async Task<bool> DeleteEmployeeAsync(int employeeId)
    {
        var employee = await context.Employees
            .Include(e => e.Machine)
            .FirstOrDefaultAsync(e => e.Id == employeeId);

        if (employee == null)
        {
            return false;
        }

        if (employee.Machine != null)
        {
            employee.Machine.EmployeeId = null;
        } 

        context.Employees.Remove(employee);
        return await SaveChangesAsync();

    }




}
