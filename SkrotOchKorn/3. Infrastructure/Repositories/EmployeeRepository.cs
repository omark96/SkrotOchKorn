using Domain.Interfaces;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class EmployeeRepository(ApplicationDbContext context) : IEmployeeRepository
{
    public async Task<bool> EmployeeNumberExists(string employeeNumber)
    {
        return await context.Employees
            .Select(e => e.EmployeeNumber == employeeNumber)
            .AnyAsync();
    }
}
