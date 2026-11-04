using Domain.Entities;
using Domain.Interfaces;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class EmploymentTypeRepository(ApplicationDbContext context) : IEmploymentTypeRepository
{
    public async Task<List<EmploymentType>> GetAllAsync()
    {
        return await context.EmploymentTypes.ToListAsync();
    }
}
