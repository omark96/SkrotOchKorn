using Domain.Entities;
using Domain.Interfaces;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace Infrastructure.Repositories;

public class EmployeeRepository(ApplicationDbContext context) : IEmployeeRepository
{
    public async Task<bool> EmployeeNumberExists(string employeeNumber)
    {
        return await context.Employees
            .Select(e => e.EmployeeNumber == employeeNumber)
            .AnyAsync();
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
            .FirstOrDefaultAsync(e => e.Id == employeeId);

    }
}
