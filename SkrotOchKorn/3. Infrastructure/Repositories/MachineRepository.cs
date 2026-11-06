using Domain.Entities;
using Domain.Interfaces;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Repositories;

public class MachineRepository(ApplicationDbContext context) : IMachineRepository
{
    public async Task<List<Machine>> GetAllAsync()
    {
        return await context.Machines.ToListAsync();
    }
}
